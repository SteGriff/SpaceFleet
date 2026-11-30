# Spec: Single-ship fleet after disband

**Status:** Open bug; reproduce and fix.

## Problem

`TODO.md` reports that a fleet of one ship can form when disbanded fleet members move away. Fleet disbanding creates separate `ShipOrgUnit` instances in `ShipOrgUnit.DisbandFleet`; later movement can merge allied units. The expected invariant is that a group with one ship is represented as an individual ship, not as a fleet.

## Goal

After disbanding a fleet, independently moving its members must not leave a one-ship fleet or create a phantom fleet. Ownership, global unit registration, ship-to-unit links, positions, and destinations must remain consistent.

## Acceptance criteria

- Disbanding an N-ship group leaves N registered one-ship units, each owning exactly one ship.
- Moving separated units does not create an extra group or alter the ship count.
- Allied arrivals may merge according to existing rules, but a group that becomes size one is represented consistently as an individual ship.
- `Player.ShipOrgs`, the universe-wide `AllShips` list, and each `Ship.OrgUnit` reference agree after disband, move, merge, and any split/reassignment.
- Add regression tests for the reported separation/movement sequence, including movement on different turns and a merge where relevant.

## Scope and implementation notes

- Trace `DisbandFleet`, `ShipOrgUnit.Move`, `ProcessEntityInteractions`, `Absorb`, and `RemoveShip` before changing behavior.
- Preserve existing destination and movement semantics unless a test demonstrates those semantics cause the bug.
- Do not infer the exact reproduction from the TODO title alone; first establish which member movement order and collection mutation produces the failure.
- Avoid changing combat or fleet naming behavior unless directly necessary to preserve the invariant.

## Open questions

- Does the failure occur when all disbanded members move away, or only when one member is already moving/arrives at a ship?
- Should same-team groups merge only on arrival, or is an intervening/overlapping location relevant? Follow current rules until product intent is clarified.
