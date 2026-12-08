## ADDED Requirements

### Requirement: Open the shared game room

The home-page lobby SHALL provide a single **Go to Room** link that opens `/room` in the same browser tab. The room SHALL render the existing shared game board and chat, whether reached from the lobby or opened directly. The room URL SHALL NOT require or include a player identifier.

#### Scenario: Open the room from the home-page lobby

- **GIVEN** a player is viewing the home-page lobby
- **WHEN** the player follows **Go to Room**
- **THEN** the browser opens `/room` in the same tab
- **AND** the player sees the shared game board and chat

### Requirement: Maintain player identity across visits

The home-page lobby and the room SHALL use the same cookie-backed player identity. A direct visit to `/room` without a player cookie SHALL establish a player identity and open the room without first sending the visitor to the lobby.

#### Scenario: Keep the lobby identity on entry to the room

- **GIVEN** a player has a player identity in the lobby
- **WHEN** the player enters the room
- **THEN** the game uses the same player identity

#### Scenario: Open the room as a first-time visitor

- **GIVEN** a visitor has no player cookie
- **WHEN** the visitor opens `/room` directly
- **THEN** the visitor sees the game board and chat without being redirected to the lobby
- **AND** the browser receives a player cookie for the identity used by the game

#### Scenario: Keep the player identity when refreshing the room

- **GIVEN** a player is viewing `/room` with a player cookie
- **WHEN** the player refreshes the page
- **THEN** the browser stays on `/room` and displays the game board and chat
- **AND** the game uses the player's existing identity
