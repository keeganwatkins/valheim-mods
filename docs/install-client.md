# Install the client mod (Windows, Steam)

FeatherEater is a BepInEx plugin. Install BepInEx first, then drop the plugin DLL in.

## 1. Install BepInEx (BepInExPack_Valheim)

1. Download the pack from Thunderstore (click "Manual Download"):
   <https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/>
2. Extract the zip somewhere. It contains a `BepInExPack_Valheim` folder, `manifest.json`, an icon
   and a README. Only the contents of the `BepInExPack_Valheim` folder get copied.
3. Find the Valheim install folder: in Steam, right-click Valheim, Manage, Browse local files.
   (Typically `C:\Program Files (x86)\Steam\steamapps\common\Valheim`, but it can be on any drive.)
4. Copy everything inside the extracted `BepInExPack_Valheim` folder into the install folder, so
   that `winhttp.dll`, `doorstop_config.ini` and the `BepInEx` folder sit next to `valheim.exe`.
5. Launch Valheim from Steam once, then quit. This creates `BepInEx\plugins`, `BepInEx\config`
   and `BepInEx\LogOutput.log`.

## 2. Install the plugin

Copy `FeatherEater.dll` into `<Valheim>\BepInEx\plugins\`.

If you have SSH access to the machine that built it, you can pull the DLL from PowerShell
(path is relative to the SSH user's home directory):

```powershell
scp <user>@<server>:valheim-mods/FeatherEater/bin/Release/net48/FeatherEater.dll "<Valheim>\BepInEx\plugins\"
```

Otherwise, build it yourself (see [Build the mod](build.md)).

## 3. Verify

Launch Valheim, quit, and open `<Valheim>\BepInEx\LogOutput.log`. It should contain:

```
FeatherEater 1.0.0 loaded
```

In game, join a server running the mod: you should be topped up to 5 feathers, and double-clicking
a feather in your inventory should consume one with no other effect.

## Troubleshooting

- **No `BepInEx` folder or log after launching:** the pack files are not next to `valheim.exe`.
- **Plugin not listed in the log:** `FeatherEater.dll` is not directly inside `BepInEx\plugins\`.
- **Access denied copying files:** run PowerShell or Explorer as administrator, or copy to a
  user folder first and move the file.
- **Broken after a Valheim update:** grab the newest BepInExPack_Valheim and repeat step 1.

## Uninstall

Delete `winhttp.dll`, `doorstop_config.ini` and the `BepInEx` folder from the Valheim install
folder (or just delete `BepInEx\plugins\FeatherEater.dll` to remove only this mod).
