/* This Source Code Form is subject to the terms of the Mozilla Public
 * License, v. 2.0. If a copy of the MPL was not distributed with this
 * file, You can obtain one at http://mozilla.org/MPL/2.0/. */

using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;

namespace GamestatsBase
{
    public class GamestatsSessionManager
    {
        public readonly ConcurrentDictionary<string, GamestatsSession> Sessions
            = new ConcurrentDictionary<string, GamestatsSession>();

        private static readonly GamestatsSessionManager m_instance = new GamestatsSessionManager();

        private long m_nextPrune;

        /// <summary>
        /// Removes expired sessions. This has to look at every session, so it
        /// does nothing if it already ran within the last minute.
        /// </summary>
        public void PruneSessions()
        {
            DateTime now = DateTime.UtcNow;
            long nextPrune = Interlocked.Read(ref m_nextPrune);
            if (now.Ticks < nextPrune) return;
            // If several requests get here at once, only one does the work.
            if (Interlocked.CompareExchange(ref m_nextPrune, now.AddMinutes(1).Ticks, nextPrune) != nextPrune) return;

            foreach (var session in Sessions)
            {
                if (session.Value.ExpiryDate < now) Sessions.TryRemove(session);
            }
        }

        public void Add(GamestatsSession session)
        {
            Sessions[session.Hash] = session;
        }

        public void Remove(GamestatsSession session)
        {
            Sessions.TryRemove(session.Hash, out _);
        }

        /// <summary>
        /// Retrieves the GamestatsSessionManager, which is shared by the whole process.
        /// </summary>
        public static GamestatsSessionManager FromContext(HttpContext context)
        {
            return m_instance;
        }

        /// <summary>
        /// Finds a session matching a player ID and URL. You may need this if
        /// the game begins a second session but needs info from the first.
        /// </summary>
        /// <param name="pid">Gamespy player ID</param>
        /// <param name="url">URL where the desired session began</param>
        /// <returns>The oldest matching session or null if none was found</returns>
        public GamestatsSession FindSession(int pid, string url)
        {
            // todo: keep a hash table of pids that maps them onto session objects
            GamestatsSession result = null;

            // todo: if there's more than one matching session, delete them all.
            // Enumerating Sessions rather than Sessions.Values avoids locking it.
            foreach (var pair in Sessions)
            {
                GamestatsSession sess = pair.Value;
                if (sess.PID == pid && sess.URL == url &&
                    (result == null || sess.ExpiryDate < result.ExpiryDate))
                {
                    result = sess;
                }
            }
            return result;
        }
    }
}
