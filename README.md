# Space Fleet

Space Fleet is a tongue-in-cheek 4X strategy game about conquering a galaxy, playable in a console or a browser terminal. Players manage planets, research technologies, build ships and fleets, issue movement orders, and fight space battles. The game world is a one-dimensional number line, with Earth at coordinate 0.

The project is written in Visual Basic and targets .NET 10. Install the .NET 10 SDK to build and run it.

## Build and run

From the repository root:

```powershell
dotnet build SpaceFleet.slnx
dotnet run --project SpaceFleet\SpaceFleet.vbproj
```

## Browser and static hosting

The standalone browser project runs the game locally in WebAssembly; no game server is required. Type commands or numbers and press Enter. Refreshing the page starts a new game; saving is not yet supported. Ship design is still a placeholder, as in the console version.

Run locally:

```powershell
dotnet run --project SpaceFleet.Web\SpaceFleet.Web.csproj
```

Publish a static site:

```powershell
dotnet publish SpaceFleet.Web\SpaceFleet.Web.csproj -c Release
```

Upload the **contents** of `SpaceFleet.Web\bin\Release\net10.0\publish\wwwroot` to any static web host. The site uses relative paths and can be hosted at a subdirectory URL ending in `/`. Serve it over HTTP(S), not `file://`; the host must serve `.wasm` as `application/wasm` and `.js` as JavaScript.

### Disco deployment

The root `Dockerfile` builds the WebAssembly site, and `disco.json` configures Disco's generator service to serve its published `wwwroot`. No application server or environment variables are required.

On a Disco server with the GitHub integration configured for this repository, create a project from `SteGriff/SpaceFleet` in the dashboard, or use:

```powershell
disco projects:add --name spacefleet --github SteGriff/SpaceFleet
disco deploy:output --project spacefleet
```

Disco deploys subsequent Git pushes automatically. To deploy without GitHub, create a project without `--github` and run `disco deploy --project spacefleet --dir .` from the repository root. See [Disco's setup guide](https://disco.cloud/docs/) for server and CLI access.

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
