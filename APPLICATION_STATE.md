# Application State Assessment

Assessed: December 1, 2026.

## Overall assessment

This is a Reversi prototype with substantial game logic, paused midway through
adding a lobby and multiple rooms. The main unfinished area is the web
application's end-to-end flow, not basic counter flipping.

This is a source-level assessment informed by the developers' [notes](TODO.md).
The application was not built or run, and tests were not executed as part of this
assessment. Implemented behavior below is identified from source, not runtime
verification.

## What is implemented

- **Game engine:** legal-move detection, captures in eight directions, turn
  switching, automatic passing, game-over detection, scoring, and player
  assignment. Games start with four randomly arranged central counters.
  See [Game.cs](Reversi/Game.cs) and [Board.cs](Reversi/Board.cs).
- **Console interface:** board display and local two-player input. Input parsing
  is fragile: malformed coordinates can throw exceptions.
  See [GameBoardUi.cs](Reversi.App/GameBoardUi.cs).
- **Web gameplay components:** clickable board, legal-move highlighting, player
  identity, scores, messages, and SignalR chat/update notifications.
  See [GridComponent.razor](Reversi.Web/BlazorComponents/GridComponent.razor).
- **Lobby domain foundations:** room creation, name trimming/validation,
  duplicate-name rejection, and basic membership operations.
  See [Lobby.cs](Reversi/Lobbies/Lobby.cs).

## Where development stopped

The latest entries in [TODO.md](TODO.md), through April 30, 2024, describe an
unfinished transition from directly opening the game to navigating through a
lobby. The latest inspected application commits are also dated April 30, 2024.

The current code supports that diagnosis:

- The [home page](Reversi.Web/Views/Home/Index.cshtml) renders the lobby instead
  of the game.
- [LobbyComponent.razor](Reversi.Web/BlazorComponents/LobbyComponent.razor)
  contains several experimental navigation approaches.
- [RoomComponent.razor](Reversi.Web/BlazorComponents/RoomComponent.razor)
  declares `/room`, while some lobby links target `/room/{UserId}`.
- There is no Blazor router or MVC room endpoint in the inspected source to
  complete that navigation.
- The lobby UI does not call the implemented lobby-domain operations.

Consequently, a complete home -> room -> two-player game experience should not
currently be assumed to work.

### Update: home-to-room navigation (December 15, 2026)

The navigation gap above is resolved by the `fix-home-room-navigation` change.
The notes above describe the December 1 state and are kept for history.

- The lobby shows one **Go to Room** link that opens `/room` in the same tab.
- `/room` is an MVC endpoint in
  [HomeController.cs](Reversi.Web/Controllers/HomeController.cs) that hosts the
  existing room component, board, and chat. It can be opened directly and
  refreshed.
- Home and room share one cookie-backed player identity; a direct visitor
  without a cookie is issued one.
- Request-level tests in
  [RoomNavigationTest.cs](Reversi.UnitTests/Web/RoomNavigationTest.cs) cover the
  link, the route, and cookie handling. Two isolated browser sessions were
  verified to play and chat in the same game.

Rooms still do not own games, and the lobby UI still does not call the
lobby-domain operations; steps 2 and 4 of the recommended focus remain open.

## Important unfinished capabilities

| Area | Current limitation |
| --- | --- |
| Multiple games | A singleton service owns one shared game; rooms do not own games. |
| Disconnect/reconnect | Disconnect does not remove a player; component disposal has player-removal notification commented out. |
| Persistence | Game state and chat are in memory; no durable storage is implemented. |
| Game lifecycle | No replay/reset flow or dedicated winner screen is wired up. |
| Draws | `GetWinner()` returns Black when scores are equal. |
| Concurrency | Some locking exists, but room validation/addition is not atomic and user lists remain mutable. |

Supporting sources:

- [Startup.cs](Reversi.Web/Startup.cs)
- [GameService.cs](Reversi.Services/GameService.cs)
- [GameHub.cs](Reversi.Web/Hubs/GameHub.cs)
- [GridComponent.razor](Reversi.Web/BlazorComponents/GridComponent.razor)
- [Chat.razor](Reversi.Web/BlazorComponents/Chat.razor)
- [Room.cs](Reversi/Rooms/Room.cs)
- [Lobby.cs](Reversi/Lobbies/Lobby.cs)
- [Game.cs](Reversi/Game.cs)

## Tests and project health

All five projects target .NET 8. NUnit tests cover numerous game rules and lobby
validation cases, but there are no web/service integration or browser tests in
the inspected [test project](Reversi.UnitTests/Reversi.UnitTests.csproj).
Their current pass/fail status is unverified.

Representative test files:

- [ConsoleTest.cs](Reversi.UnitTests/ConsoleTest.cs)
- [ReversiTest.cs](Reversi.UnitTests/ReversiTest.cs)
- [LobbyTest.cs](Reversi.UnitTests/Lobbies/LobbyTest.cs)
- [RoomNameTest.cs](Reversi.UnitTests/Lobbies/RoomNameTest.cs)

[TODO.md](TODO.md) is a chronological development journal, not a reliable
outstanding-task checklist: later entries supersede several earlier unchecked
items.

At assessment time, OpenSpec contains no capability specs or active changes.
The recently installed template provides workflow infrastructure, not an
existing specification of this application's behavior.

## Recommended next focus

Establish one reliable vertical slice:

1. Open the lobby.
2. Create or join a room.
3. Preserve user identity through navigation.
4. Let two browsers play the same room-specific game.

Prioritize that end-to-end path before further broad refactoring.
