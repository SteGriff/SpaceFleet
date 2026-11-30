# Spec: Single-ship fleet after disband

**Status:** Implemented; regression tests added.

## Problem

`TODO.md` reports that a fleet of one ship can form when disbanded fleet members move away. Fleet disbanding creates separate `ShipOrgUnit` instances in `ShipOrgUnit.DisbandFleet`; later movement can merge allied units. The expected invariant is that a group with one ship is represented as an individual ship, not as a fleet.

## Goal

After disbanding a fleet, independently moving its members must not leave a one-ship fleet or create a phantom fleet. Ownership, global unit registration, ship-to-unit links, positions, and destinations must remain consistent.

## Acceptance criteria

- Disbanding an N-ship group leaves N registered one-ship units, each owning exactly one ship.
- Moving separated units does not create an extra group or alter the ship count.
- Allied arrivals may merge according to existing rules, but a group that becomes size one is represented consistently as an individual ship.
- Units belonging to different players remain separate even if their players are on the same team; merging must not transfer ownership.
- `Player.ShipOrgs`, the universe-wide `AllShips` list, and each `Ship.OrgUnit` reference agree after disband, move, merge, and any split/reassignment.
- Add regression tests for the reported separation/movement sequence, including movement on different turns and a merge where relevant.

## Scope and implementation notes

- Trace `DisbandFleet`, `ShipOrgUnit.Move`, `ProcessEntityInteractions`, `Absorb`, and `RemoveShip` before changing behavior.
- Preserve existing destination and movement semantics unless a test demonstrates those semantics cause the bug.
- Do not infer the exact reproduction from the TODO title alone; first establish which member movement order and collection mutation produces the failure.
- Avoid changing combat or fleet naming behavior unless directly necessary to preserve the invariant.

## Implemented behavior

- A stationary disbanded unit does not automatically re-merge with stationary siblings from the same disband. Once a unit moves, it can merge again on arrival.
- Unrelated same-owner units retain the existing same-location merge behavior.
- A merge removes the absorbed unit from both registries and redirects its ships to the surviving unit. Processing of the removed unit's movement interactions stops immediately.
