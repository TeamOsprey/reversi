## Why

The home page shows a lobby, but its experimental room links do not lead to a hosted game page. A working path to the existing shared room is needed before extending the lobby to support multiple rooms.

## What Changes

- Replace the competing lobby controls with one **Go to Room** link that opens `/room` in the same tab.
- Make `/room` directly accessible and refreshable, with the existing game board and chat.
- Preserve the browser's player identity between the lobby and room. Give a direct visitor a player identity if they do not have one, without putting the player ID in the URL.
- Keep room selection, room creation, membership rules, and game lifecycle changes out of scope.

## Capabilities

### New Capabilities

- `shared-room-navigation`: Open the existing shared game room from the home-page lobby or directly, with consistent player identity.

### Modified Capabilities

None.

## Impact

- Affects the web app's home and room views, lobby navigation, and player-cookie handling.
- Reuses the existing Blazor game board, chat, shared game service, and SignalR hubs. No new runtime dependency or change to the lobby domain is needed.
