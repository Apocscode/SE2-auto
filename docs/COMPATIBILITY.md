# Compatibility research

Baseline: local SE2 executable 4.1.1.97, .NET 9. No gameplay prototype tested.

Candidate engine components found in bundled XML documentation:
- ConveyorSystemComponent: reachable inventories and connection checks.
- InventorySystemComponent: asynchronous transfers by item and item definition.
- ResourceDistributorComponent: available/consumed resource statistics.
- ResourceContainerComponent: storage state.
- ItemConverterComponent: conversion queue data and recipe processing.
- LcdPanelSurfaceState: text, images and surface settings.
- ModCompilationDescriptor and ModWhitelistProvider: scripting infrastructure.

Engine metadata is not a supported ModAPI guarantee. Next checks are scripting
whitelist eligibility, lifecycle registration, thread/authority requirements,
LCD update replication and safe production queue mutation.

## Current prototype limits

The first read-only helper compiles against the installed 4.1.1.97 game
assemblies. Compilation confirms signatures, not whitelist permission or runtime
support. It deliberately has no registration until the supported loading path is
verified. No inventory or production mutators are used. LCD writes still need
an appropriate simulation context and multiplayer testing.

Inventory totals use inbound reachability for a selected item, including its
conveyor filter, and a caller-provided permission set. They are not a complete
all-items network census. The 256-inventory limit bounds counted inventories,
not graph traversal time; scheduling and performance remain unverified.

## Related SE2 Workshop items

- [HaxInventory](https://steamcommunity.com/sharedfiles/filedetails/?id=3859904996):
  author advertises sorting, stock targets and display blocks; requires a
  HaxInventory/Pulsar plugin, single-player preview. Linked source returned 404.
- [Base Stats LCD](https://steamcommunity.com/sharedfiles/filedetails/?id=3866140550):
  author targets 4.1, requires `-loadScripts`, excludes connector-docked ships.
- [Captain's LCD Pack](https://steamcommunity.com/sharedfiles/filedetails/?id=3837611925):
  custom monitors; advanced telemetry apps are described as future goals.

These are author claims, not local compatibility tests. None was installed.
