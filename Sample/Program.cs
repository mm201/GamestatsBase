/* This Source Code Form is subject to the terms of the Mozilla Public
 * License, v. 2.0. If a copy of the MPL was not distributed with this
 * file, You can obtain one at http://mozilla.org/MPL/2.0/. */

using System.Linq;
using GamestatsBase;
using Microsoft.AspNetCore.Builder;

WebApplication app = WebApplication.Create(args);

Map<Sample.dummy>("/dummy.asp");
Map<Sample.tetrisds.store>("/tetrisds/store.asp");

Map<Sample.pokedungeonds.web.common.setProfile>("/pokedungeonds/web/common/setProfile.asp");
Map<Sample.pokedungeonds.web.rescue.rescueExist>("/pokedungeonds/web/rescue/rescueExist.asp");
Map<Sample.pokedungeonds.web.rescue.rescueList>("/pokedungeonds/web/rescue/rescueList.asp");

Map<Sample.pokedngnwii.web.common.setProfile>("/pokedngnwii/web/common/setProfile.asp");
Map<Sample.pokedngnwii.web.rescue.rescueCheck>("/pokedngnwii/web/rescue/rescueCheck.asp");
Map<Sample.pokedngnwii.web.rescue.rescueComplete>("/pokedngnwii/web/rescue/rescueComplete.asp");
Map<Sample.pokedngnwii.web.rescue.rescueEntry>("/pokedngnwii/web/rescue/rescueEntry.asp");
Map<Sample.pokedngnwii.web.rescue.rescueExist>("/pokedngnwii/web/rescue/rescueExist.asp");
Map<Sample.pokedngnwii.web.rescue.rescueList>("/pokedngnwii/web/rescue/rescueList.asp");
Map<Sample.pokedngnwii.web.rescue.rescueReceive>("/pokedngnwii/web/rescue/rescueReceive.asp");
Map<Sample.pokedngnwii.web.rescue.rescueRegist>("/pokedngnwii/web/rescue/rescueRegist.asp");
Map<Sample.pokedngnwii.web.rescue.rescueThanks>("/pokedngnwii/web/rescue/rescueThanks.asp");

#if DEBUG
// Lists the active sessions.
app.MapGet("/sessions", (HttpContext context) =>
{
    var sessions = GamestatsSessionManager.FromContext(context).Sessions;
    return string.Join("\n", sessions.Values.Select(s =>
        $"Game ID: {s.GameId}\nPID: {s.PID}\nToken: {s.Token}\nHash: {s.Hash}\nURL: {s.URL}\nExpires: {s.ExpiryDate:u}\n"));
});
#endif

app.Run();

void Map<T>(string path) where T : GamestatsHandler, new()
{
    app.Map(path, context => new T().ProcessRequestAsync(context));
}
