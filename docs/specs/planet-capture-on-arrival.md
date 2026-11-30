# Spec: Planet capture on arrival

**Status:** Implemented.

## Problem

The original landing flow claimed planets immediately, before resolving space combat, and did not update the former owner's roster. Capture now has explicit timing, interruption, ownership-transfer, and reporting rules.

## Acceptance criteria

- A ship that is still moving cannot capture a planet merely by passing its coordinate.
- An arrived unit at an eligible non-friendly planet enters the agreed capture flow.
- A planet cannot be claimed multiple times by repeated turn processing.
- On successful capture, planet ownership, both players' planet rosters, and territory bounds are consistent.
- Interrupted or contested captures leave ownership unchanged and produce an understandable report/message.
- Deterministic tests cover empty, friendly, enemy-owned, and arrival/pass-through cases.

## Implemented rules

- Both human and enemy units can capture unowned or opposing-team planets, not planets belonging to their team.
- Resolve movement and combat before capture. Hostile survivors at a planet block capture.
- Uninhabited planets are captured immediately. An inhabited planet requires one full uncontested week of occupation by the same player; another of that player's ships may take over.
- Occupation continuity is checked at the start and end of each weekly movement phase. An absence, a hostile ship at the start or end, or a battle at the coordinate interrupts progress. Once the battle is won, a new occupation may begin.
- When multiple eligible planets share a coordinate, each unit targets the first eligible planet in galaxy order. After it is captured, the next may be targeted on a subsequent week.
- Capture messages appear in the weekly report, including starts, interruptions, blocking, and completion.
- Transfers update planet rosters and territory. A lost construction or feeder planet is replaced by another owned planet if available. A player with no planets cannot build ships; loss of the human's last planet ends the game.
- When a human captures a generic planet, it is converted to `MyPlanet` and the galaxy, star, owner roster, and construction/feeder references are updated.
