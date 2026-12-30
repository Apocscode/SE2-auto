# Asset workflow

## Verified local SDK

Installed at `G:\SteamLibrary\steamapps\common\Space Engineers 2 - Mod SDK`.
Steam reports the installation complete. The Mod HUB and Editor executables
both report version 4.1.1.97, matching the installed game's executable.

- Launch `Editor\VRAGE3.ModHUB.exe` through Steam Tools.
- Example source assets are in `ExampleMod1`.
- The vanilla project is `GameData\Vanilla\Vanilla.vrgproj`.
- The supplied Blender materials are in
  `BlenderMaterialLibrary\SE2Decal&Material.zip`.

The material library has not yet been registered in Blender. Mod HUB created
the project in `mod\SE2 auto`, and the Editor opened it successfully.
Export/import validation remains to be tested.

## Creating assets

1. Install Space Engineers 2 - Mod SDK from Steam's Tools library.
2. Open the existing mod in VRAGE3 Mod HUB and the Mod Editor.
3. Inspect vanilla LCD, cargo and control-block prefabs. Use partial copies to
   preserve suitable components and material references without changing vanilla.
4. Model original housings in Blender using Keen's VRAGE Tools. Match the game
   scale, mount geometry, conveyor ports and paintable industrial materials.
5. Use the add-on's export workflow supported by the installed SDK. Configure
   collision geometry, mount points, construction stages and LCD surfaces.
6. Configure block definitions, names, icons, recipes and G-screen placement in
   the Mod Editor. Test placement, terminal use and save/load in a test world.

Prefer a coordinated wall display, desk console, computer and labelled-cargo
family. Keep materials restrained, bevels readable and indicators functional.
Use the existing LCD rendering components before designing a new renderer.

The first native LCD partial copy, `SE2AutoNetworkDisplay150.partialdef`, was
created in the Editor with related client/server definitions. Its metadata has
no processing problems. This verifies the partial-copy workflow only; distinct
block/G-menu configuration and a Blender export/import round trip remain pending.

Blender 5.3.1 is installed locally. VRAGE Tools 0.3.1's release notes state it was
tested through Blender 5.0. The user confirmed GUI enablement on 5.3.1; a full
asset export/import round trip remains required.

References:
- https://2.spaceengineersgame.com/modding-guides/
- https://github.com/KeenSoftwareHouse/Blender-VRAGE-Tools

Keep original `.blend` sources and appropriately licensed textures under `assets`
once created. Do not commit copied game archives or another author's assets.
