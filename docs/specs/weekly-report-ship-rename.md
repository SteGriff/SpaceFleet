# Spec: Rename newly built ship

**Status:** Open feature.

## Problem

The weekly report should offer a keystroke to rename a newly completed ship. The requested example changes the designation from `Terran drone df12ec` to `Terran drone Victory` while keeping the design name unchanged.

## Goal

Let the player assign a readable per-ship designation at ship completion without changing the shared ship design or other ships built from it.

## Acceptance criteria

- Only when a ship was built for the current report, offer a clearly described rename choice.
- Choosing rename prompts for a designation and updates only that ship's designation.
- The ship's `DesignName` and design stats remain unchanged.
- Renaming one ship does not rename its design or any other ship sharing that design.
- Cancel/blank input follows an explicit, consistent rule and leaves the existing designation intact unless a product decision says otherwise.
- Non-interactive paths/tests do not block waiting for console input.
- Add tests for rename, unchanged design name, unchanged sibling ship names, and cancellation.

## Scope and implementation notes

- Trace `TryBuildShip`, `ShipJustBuilt`, `CurrentlyBuilding`, and `WeeklyReport` to identify the actual newly created ship. Do not assume the active design object is the built instance.
- Confirm whether `Ship.Name` is the mutable designation and how generated default designations are formed.
- Keep prompting in the report/presentation flow; keep ship identity mutation in the model.

## Open questions

- Is the rename offered automatically or selected by a key in the report?
- What should happen for an empty name or a designation already used by another ship?
- Should the report display the old and new names, or only the resulting name?
