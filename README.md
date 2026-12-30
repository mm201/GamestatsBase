# GamestatsBase

This is a library to assist with implementing custom HTTP Gamestats servers as
used by some games formerly hosted by the GameSpy network.

Since my experience with the protocol is limited to Nintendo DS games, there
are bound to be some design assumptions I've made along the way which may not
always hold. If this library doesn't support a particular game's usage, please
send a pull request or open an issue. Please send packet captures with any pull
requests or new issues so I can verify your fix.

## Usage

Inherit from GamestatsBase.GamestatsHandler, implement your gamestats logic in
ProcessGamestatsRequest, and add a constructor where you provide the
game-specific secret constants. (These constants will be contained within the
game binary and helping you find them is outside the scope of this project.)
Then map each of the game's .asp URLs to your handler in an ASP.NET Core app:

    app.Map("/game/page.asp", context => new MyHandler().ProcessRequestAsync(context));

Please see the included (albeit incomplete) Tetris DS example and the more
robust [Poké Classic Framework](https://github.com/mm201/pkmn-classic-framework)
project for examples of this library in use.

## Running the sample

Install the .NET 10 SDK and ASP.NET Core runtime. Then, from the root of this repository:
`dotnet run --project Sample --urls http://0.0.0.0:8080`

Active sessions are listed at `/sessions` in debug builds. Formatting is checked by `dotnet build`. To fix it:

```shell
dotnet format GamestatsBase
dotnet format Sample
```

## Note

This is still a work in progress and I make no promises that there won't be
breaking changes in the future.
