# Steam Workshop release preparation

Status: preparation only. No release version, Workshop item or gameplay package
exists yet. Public GitHub source is not an installable Workshop mod.

## Packaging route

Use Space Engineers 2 - Mod SDK and the official VRAGE3 Mod HUB to create, test,
build and publish the content project. Do not substitute an SE1 publishing
manifest or assume its packaging conventions apply to SE2.

Keep development tools and gameplay content separate. Package only the content
and logic required by the verified installation route. Exclude game binaries,
SDK files, downloaded installers, source backups, personal paths and local logs.

If a plugin is required, explain that subscribing to Workshop blocks alone is
insufficient. Verify plugin installation and version compatibility independently.
Do not advertise Workshop-only installation until it has been tested.

## Release gates

- [ ] A working read-only Network Display exists and has been tested in-game.
- [ ] Every advertised feature is implemented; planned features are labelled.
- [ ] Tested game, SDK, mod and optional plugin versions are recorded.
- [ ] Supported scripting access and lifecycle registration are established.
- [ ] Dependencies and any launch options are confirmed, not speculative.
- [ ] New subscriptions install successfully in a clean test world.
- [ ] Block placement, mount points, conveyors, icons and terminal controls work.
- [ ] Display updates, inventory scope and disconnected states are accurate.
- [ ] Save/load and game restart preserve settings and resume safely.
- [ ] Mod-disabled and removal behavior is documented; valuable saves are backed up.
- [ ] Any item transfers respect filters, ownership, reserves and capacity.
- [ ] Stock rules account for queued production and cannot create transfer loops.
- [ ] Docking/undocking, split networks and competing controllers are tested.
- [ ] Dedicated-server and multiplayer claims are backed by separate tests;
      otherwise the listing explicitly limits support.
- [ ] Performance is measured on small and large networks: scan/update duration,
      worst spikes, steady-state cost and display/controller counts.
- [ ] Artwork and code redistribution rights, credits and license are resolved.
- [ ] Version number, release notes, known issues and support instructions are ready.
- [ ] Final package contains no credentials, machine diagnostics or unrelated files.
- [ ] User explicitly approves creating/publishing the Workshop item.

## Store assets

Prepare an original preview image and in-game screenshots after blocks work:

1. Wall display showing actual inventory and resource telemetry.
2. Central computer settings, only if implemented in the release.
3. Conveyor-network example showing scope and docking behavior.
4. Block family and scale comparison.

Check the current Mod HUB upload requirements before choosing image dimensions
and formats. Use real gameplay captures; do not present concept art as working
features or reuse another mod's artwork without permission.

## Publication and updates

1. Complete the checklist and revise the listing to match tested functionality.
2. Build and launch through Mod HUB/Editor in a disposable test world.
3. Obtain explicit approval for Steam publication and any applicable agreements.
4. Publish with the official HUB. Record the assigned Workshop ID and URL.
5. Subscribe/download the published item and repeat clean-install checks.
6. Tag the matching Git commit only after the release is verified.
7. Preserve the Workshop item ID for updates; document migrations and rollback.

Steam publication is manual approval-gated, not part of GitHub CI. The current
CI builds the development probe only and does not validate gameplay content.

Reference: https://steamcommunity.com/sharedfiles/filedetails/?id=3484180972
