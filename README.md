# Space Fleet

Space Fleet is a tongue-in-cheek, console-based 4X strategy game about conquering a galaxy. Players manage planets, research technologies, build ships and fleets, issue movement orders, and fight space battles. The game world is a one-dimensional number line, with Earth at coordinate 0.

The project is written in Visual Basic and targets .NET 10. Install the .NET 10 SDK to build and run it.

## Build and run

From the repository root:

```powershell
dotnet build SpaceFleet.slnx
dotnet run --project SpaceFleet\SpaceFleet.vbproj
```

## Tests

The tests use MSTest and can be run with:

```powershell
dotnet test SpaceFleet.slnx
```

Run a single test by filtering on its method name:

```powershell
dotnet test SpaceFleetTests\SpaceFleetTests.vbproj --filter "FullyQualifiedName~SumOfAllLowerIntegers_BaseCase"
```

## Teams

The game currently has two teams: Human (`0`) and Enemy (`1`). Enemies only oppose the human player; they do not fight one another.

## License

This work is in the public domain under the [Unlicense](https://unlicense.org/).
