# Spec: Output device abstraction

**Status:** Partially addressed by the browser terminal; general output abstraction remains open.

## Problem

The TODO requests distinct interactive-console and stdout output devices, with room for future destinations such as web, to enable more tests without interactive console I/O. Console reads, writes, cursor operations, colors, and clears are currently used throughout orchestration and model/presentation code. Some routines already accept delegates for input, but this seam is inconsistent.

## Goal

Make user-facing I/O replaceable while keeping game rules independent of terminal APIs. Support an interactive terminal implementation and a plain stdout/non-interactive implementation alongside the existing browser terminal.

## Acceptance criteria

- Core rules do not directly call `Console` for ordinary game output or input.
- Existing interactive gameplay retains its current prompts, output, and input semantics through the interactive implementation.
- A plain stdout implementation works when output is redirected and does not rely on cursor movement, screen clearing, or color.
- Tests can provide deterministic input and capture output without changing process-global `Console` state.
- Terminal-only operations (colors, clear, cursor positioning) have a defined fallback/no-op behavior when unsupported.
- Incremental migration is possible; no broad rewrite of all presentation is required in the first step.

## Design constraints

- Keep orchestration/presentation in `SpaceFleet.vb` and move game rules/state changes into model classes.
- Prefer a small capability-oriented interface and explicit injection over a global static output singleton.
- Preserve testability seams already present, such as wait/input delegates, while consolidating them where useful.
- Avoid introducing a network protocol, dependency injection framework, or elaborate formatting framework in this work.

## Initial investigation

Direct `Console` usage appears in the main module, battle, ship/planet drawing, race rendering, and menus. `WebGameSession` accepts line-oriented input and provides text output for the WebAssembly host, but captures battle output by temporarily changing process-global `Console.Out`; it is not the general I/O abstraction envisioned here. `SpaceBattle` accepts a read-line delegate, and report methods accept a wait action. Inventory remaining call sites before choosing interface boundaries.

## Migration approach

1. Define the minimal I/O operations required by a focused use case and test them with a fake.
2. Move one vertical path (for example report or battle) behind the interface.
3. Keep the interactive behavior intact; add a plain redirected-output implementation.
4. Migrate remaining direct I/O in small batches, removing obsolete seams when their replacements are fully wired.
