# Copilot instructions

## Build and tests

Install the .NET 10 SDK, then run these from the repository root:

```powershell
dotnet build SpaceFleet.slnx
dotnet test SpaceFleet.slnx
dotnet run --project SpaceFleet\SpaceFleet.vbproj
```

Run one MSTest test by method name:

```powershell
dotnet test SpaceFleetTests\SpaceFleetTests.vbproj --filter "FullyQualifiedName~SumOfAllLowerIntegers_BaseCase"
```

There is no separate lint command configured.

For the browser game, run `dotnet run --project SpaceFleet.Web\SpaceFleet.Web.csproj`. Publish the static site with `dotnet publish SpaceFleet.Web\SpaceFleet.Web.csproj -c Release`; deploy the contents of `SpaceFleet.Web\bin\Release\net10.0\publish\wwwroot`.

## Iteration workflow

After each successful iteration that builds, commit the completed changes and push them to the remote. Run the relevant tests before committing.

## Architecture

- `SpaceFleet/SpaceFleet.vb` is the console application's entry point and turn controller. It initializes the game, advances weekly economy/research/build/movement/combat, and routes keyboard choices to the management and reporting routines.
- `SpaceFleet.Web` is a standalone Blazor WebAssembly terminal. `SpaceFleet.Browser.Core` compiles the shared Visual Basic sources as a library; `WebGameSession` provides line-oriented commands and reuses the movement, combat, and capture rules. The console entry point remains separate.
- The game model is organized around players, planets, and ships. `Player` owns planets, technology, ship designs, and ship groups; `Human` and `Enemy` specialize player behavior. `PlanetCapture` converts newly human-owned generic planets into `MyPlanet` instances and updates galaxy and star references; `MyPlanet` provides growth, income, and research.
- The galaxy is a one-dimensional integer coordinate line. `IConsoleEntity` lets planets and ship groups share map display and location behavior. `Map` collects those entities and orders them by coordinate for console output.
- A `Ship` is a design/individual combatant; `ShipOrgUnit` is the movable unit and may contain a fleet. Ship groups update both their owner's roster and the universe-wide ship list. Movement resolves encounters: enemy groups engage, while allied groups can merge. `SpaceBattle` resolves combat among engaged ships.
- Planet and enemy generation share a `Random` instance passed in from startup. Interactive routines that need input can receive delegates, allowing tests to supply a non-interactive callback.
- Capture is resolved after movement and combat: uninhabited planets are captured immediately; inhabited planets require an uncontested week held by the same player. Losing the human's last planet ends the game.

## Repository conventions

- The game and tests use Visual Basic; the Blazor host uses C# and Razor. The SDK-style projects use implicit source-file inclusion, so new `.vb` files under each project directory are compiled automatically.
- Keep tests in `SpaceFleetTests` as MSTest `[TestClass]` / `[TestMethod]` methods. `Mocks.vb` provides shared player and ship setup helpers.
- Treat the console application module as the orchestration and presentation layer; game rules and state transitions generally live in the model classes. Preserve delegate-based input seams when extending interactive behavior so it can be exercised without console input.
- The shared `Team` enum in `TeamNumber.vb` uses integer values `Human = 0` and `Enemy = 1`; use those named values when assigning or comparing teams.
