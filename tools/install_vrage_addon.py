"""Install the verified official VRAGE add-on in Blender's user configuration."""

import sys
from pathlib import Path

import addon_utils
import bpy

arguments = sys.argv[sys.argv.index("--") + 1:]
if len(arguments) != 1:
    raise ValueError("Pass the verified VRAGE Tools ZIP after --")

archive = Path(arguments[0]).resolve(strict=True)
config = Path(bpy.utils.user_resource("CONFIG", create=True))
preferences = config / "userpref.blend"
backup = config / "userpref.before-se2-auto.blend"
if preferences.exists():
    if not backup.exists():
        backup.write_bytes(preferences.read_bytes())
    print(f"Preferences backed up to {backup}")

if bpy.ops.preferences.addon_install(filepath=str(archive), overwrite=False) != {"FINISHED"}:
    raise RuntimeError("VRAGE Tools installation did not finish")
if bpy.app.background:
    print("VRAGE Tools installed. Enable it in Blender Preferences > Add-ons.")
    print("Headless enablement is unsupported because this add-on initializes GPU drawing.")
    sys.exit(0)
addon_utils.enable("vrage_tools", default_set=True, persistent=True)
if not addon_utils.check("vrage_tools")[1]:
    raise RuntimeError("VRAGE Tools is not loaded")
if bpy.ops.wm.save_userpref() != {"FINISHED"}:
    raise RuntimeError("Blender preferences were not saved")
print(f"VRAGE Tools installed and enabled in Blender {bpy.app.version_string}")
