# Spec: Planet capture on arrival

**Status:** Open feature; capture rules need product decisions.

## Problem

The TODO proposes beginning capture when a ship stops moving at a non-friendly planet and asks whether uninhabited planets are captured instantly. Current `ProcessMovement` invokes `PlanetLanding.Land` on arrival at a claimable planet. That routine presents a landing, treats conquest as successful, and calls `Planet.Claim`; it does not model a capture duration or contest.

## Goal

Define and implement a predictable arrival-to-ownership flow for eligible planets. Ensure ownership and roster state changes happen once, at the agreed capture completion point.

## Acceptance criteria

- A ship that is still moving cannot capture a planet merely by passing its coordinate.
- An arrived unit at an eligible non-friendly planet enters the agreed capture flow.
- A planet cannot be claimed multiple times by repeated turn processing.
- On successful capture, planet ownership, both players' planet rosters, and territory bounds are consistent.
- Failed, interrupted, or contested captures leave ownership unchanged and produce an understandable report/message.
- Add deterministic tests for empty, friendly, enemy-owned, and arrival/pass-through cases according to the final rules.

## Decisions required before behavior is finalized

- Is capture immediate on arrival, or does it take one or more turns?
- Is an uninhabited planet instant to capture? Does an inhabited enemy planet require combat, a garrison check, or any other condition?
- Can a ship group capture while engaged, and does movement away interrupt capture?
- Which unit types/groups can capture; are multiple arriving groups combined?
- Should an allied planet ever be considered eligible? Current `ClaimableBy` defines eligibility by owner/name, so clarify this if requirements differ.
- What are the exact user-visible messages and when should the landing prompt wait for input?

## Scope and constraints

- Separate eligibility, capture state/rules, ownership mutation, and presentation sufficiently to test the rule without interactive console input.
- Preserve current direct landing behavior until the open rules are decided; this document does not silently choose an instant or delayed-capture model.
- Review `Planet.Claim` for transfer behavior: it assigns the new owner and adds to the claimant's planet list, but does not currently remove the planet from a previous owner's list.
