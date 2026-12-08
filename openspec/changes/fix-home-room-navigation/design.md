## Context

The [proposal](proposal.md) restores the path from the home-page lobby to the game described in the [room navigation spec](specs/shared-room-navigation/spec.md). MVC hosts the home view, which embeds the lobby as a Blazor component. There is no Blazor router, so the room component's `@page` directive does not make `/room` reachable. The home view alone reads or creates the player cookie. The board and chat already run as server-side Blazor components using the shared game service and existing SignalR hubs.

## Goals / Non-Goals

**Goals:**

- Serve one bookmarkable room URL and use it for the lobby link.
- Resolve the same player identity on home and room requests, including a direct room visit without a cookie.
- Keep the board and chat interactive without changing how games or chat are managed.

**Non-Goals:**

- Add a Blazor router, selectable rooms, lobby membership, or games per room.
- Change player-slot cleanup, cookie authentication, game state storage, or SignalR behavior.

## Decisions

1. **Route the room through MVC.** Add a named `GET /room` action to `HomeController` and a room view that uses the shared layout. Generate the destination in the home view from the named route and pass it to the lobby component, which renders a regular same-tab anchor. Remove the experimental controls and unused lobby and room route declarations. This follows the current hosting model; adding a Blazor router would add another navigation layer for one destination. Toggling the room inline would not give visitors a directly accessible URL.
2. **Resolve the player ID before rendering either view.** Move the current `ReversiPlayerCookie` lookup and creation into a single controller helper, keeping the existing cookie name, ID generation, and expiry. Pass the resolved ID through the views to the lobby and room components and from the room to the board. On a first request, pass the newly created ID rather than relying on the response cookie already being available on that request. Unlike a route parameter, the cookie preserves the browser's identity when a player bookmarks or shares the room URL.
3. **Use interactive server rendering for the room.** Render the room component with `RenderMode.Server` so the board and chat start their hub connections when the Blazor circuit connects, not during both prerendering and interactive initialization. The existing layout already loads the Blazor Server script. A static render would display markup but not support moves or chat.

### Room navigation flow

```mermaid
sequenceDiagram
    actor Browser as Player browser
    box Reversi.Web
        participant MVC as MVC room endpoint
        participant Room as Blazor room component
        participant Live as Existing game and chat
    end
    Browser->>MVC: GET /room via Go to Room or direct visit
    MVC->>MVC: Reuse the player cookie or issue one
    MVC-->>Browser: Return the room page
    Browser->>Room: Connect the server-side Blazor circuit
    Room->>Live: Use the existing game service and SignalR hubs
    Room-->>Browser: Show the board and chat
```

- MVC owns the URL and transfers the resolved ID to the room component.
- The browser's Blazor circuit reaches the room inside the same web app; it does not carry the ID in the room URL.
- The flow assumes one in-process shared game. The existing game and chat services are not replaced or partitioned.

## Risks / Trade-offs

- **A reachable URL can still show an unusable room** if the Blazor circuit or hubs fail to connect. Verify the interactive board and chat in a running browser, not just an HTTP 200 response.
- **The board appears after the circuit connects.** This avoids starting duplicate hub connections during prerendering.
- **Leaving the room still does not release a player slot.** Run the shared-game check against a fresh server and treat seat cleanup as a separate lifecycle change.

## Migration Plan

Deploy the MVC route, room view, and lobby link together. Existing player cookies remain valid; no data migration or server reconfiguration is needed. Roll back the route and link together if needed.

## Open Questions

None. There are no repository ADRs in force for this change.
