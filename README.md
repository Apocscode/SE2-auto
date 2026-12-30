# SE2 auto

Custom Space Engineers 2 blocks for conveyor-network monitoring and logistics,
configured through block controls rather than player-written scripts.

## Planned blocks

- **Network Display (read-only):** inventory, power, gas storage, production
  status, shortages and docking information.
- **Logistics Computer:** inventory minimum/target/maximum rules, storage
  priorities, requests, production targets and docked-ship supply profiles.
- **Labelled Cargo:** category labels, protected reserves and overflow routing.

Inventory scope follows reachable conveyor paths and filters. Power telemetry
uses the appropriate resource/grid network, not conveyor connectivity alone.
Docked ships require explicit permission before their inventory is managed.

## Current status

This is a development prototype, **not an installable gameplay mod**.
The installed game reports version 4.1.1.97 and targets .NET 9.
Bundled documentation contains inventory transfer, conveyor reachability,
resource statistics, production queue and LCD components. Their presence does
not establish script whitelist access or compatibility.

The first milestone is a read-only inventory/LCD prototype. A plugin is an
option only if ordinary mod scripting cannot provide the required access.
No loader, plugin or launch-option modifications are made by this project.

The official Mod HUB created the content project in `mod\SE2 auto`, and the
Editor successfully loaded it. The native LCD partial copy has its own asset
identity. It is not yet a separately configured G-menu block.

`src\ReadOnlyPrototype` compiles inventory reading and LCD text updates against
the installed engine. It has no runtime registration or scheduler yet; public
API compilation is not proof of mod-script eligibility or gameplay operation.

## Development tools

- x64 .NET SDK 9.
- Blender with Keen's VRAGE Tools add-on.
- Space Engineers 2 and **Space Engineers 2 - Mod SDK** (Steam Tools, app 3578990).
- Git and GitHub CLI.

### Inspect local API metadata

```powershell
dotnet build .\tools\ApiProbe\ApiProbe.csproj
dotnet run --project .\tools\ApiProbe -- --game-directory "R:\SteamLibrary\steamapps\common\SpaceEngineers2\Game2" --output ".\logs\api-probe.json"
```

The probe reads assembly metadata without executing game code. It reports
candidate types and public methods; it does **not** test mod whitelist access.
Game assemblies, assets, runtime logs and local machine reports are not uploaded.

### Build the read-only API prototype

Use your own matching game installation:

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' build `
  '.\src\ReadOnlyPrototype\ReadOnlyPrototype.csproj' --configuration Release `
  '-p:SE2GameDirectory=R:\SteamLibrary\steamapps\common\SpaceEngineers2\Game2'
```

This build does not install or run the mod. Game DLLs are not redistributed,
and GitHub CI only builds the metadata probe.

See [asset workflow](docs/ASSETS.md), [compatibility research](docs/COMPATIBILITY.md)
and [progress](docs/PROGRESS.md). Local installation and probe logs go in `logs`.

## Steam Workshop release

Release preparation is tracked in [the Workshop checklist](docs/WORKSHOP.md),
with a [listing draft](docs/WORKSHOP-LISTING.md). Publish through the official
VRAGE3 Mod HUB only after gameplay validation and explicit release approval.
No Workshop item has been created or uploaded.

## Performance and safety

- One shared service per managed network, with cached discovery and bounded work.
- Stagger checks; do not rescan the entire world every frame.
- Count queued production as well as existing inventory.
- Respect routes, ownership, reserves and machine compatibility.
- Report blocked work; never discard items or fabricate success.
- Validate on a separate test world before using valuable saves.

## Licensing

No redistribution license has been selected yet. Do not copy third-party mod
code or assets without compatible licensing or permission. Use the official
SDK workflow and comply with its EULA for game content.
