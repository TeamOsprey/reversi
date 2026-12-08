## 1. Capture the navigation regression

- [ ] 1.1 Add focused request-level regression tests against the web host for the [navigation spec](specs/shared-room-navigation/spec.md). Check that home emits exactly one **Go to Room** link to `/room`, a fresh direct request to `/room` returns the room without a redirect and sets a player cookie, and an existing cookie is not replaced on room entry or refresh. Run the tests before changing the web app and confirm that the missing route or competing controls make them fail.

## 2. Wire up the shared room

- [ ] 2.1 Follow the [design](design.md) to move player-cookie lookup and creation into a single MVC helper used by home and the new named `GET /room` action. Pass the resolved identity to the matching view and component on the same request.
- [ ] 2.2 Host the existing room component with interactive server rendering in the room view. Replace the lobby's experimental controls with one same-tab anchor generated from the named MVC route, and remove the obsolete component route declarations. Run the focused regression tests and confirm they pass.

## 3. Verify and document

- [ ] 3.1 With a fresh server and separate browser contexts, open the room from home and directly without a cookie. Confirm both show the board and chat, use distinct player identities in the same game, and see an accepted move and a chat message from the other context. Refresh one room tab and confirm it keeps the same room URL and player identity.
- [ ] 3.2 Update the home-to-room status in [APPLICATION_STATE.md](../../../APPLICATION_STATE.md) without changing the historical notes. Run the existing NUnit tests and `openspec validate fix-home-room-navigation --type change --strict` before archive.
