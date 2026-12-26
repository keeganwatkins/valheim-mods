# Install the server mod (Ubuntu dedicated server)

The same `FeatherEater.dll` is used on the server and clients. The server holds the config; players
without the mod are unaffected.

These steps assume the server lives in `/home/valheim/server` and runs as the `valheim` user under
systemd. Adjust paths and names to match your setup.

## 1. Install BepInEx (BepInExPack_Valheim)

Use a fresh directory for the download, since the zip is untrusted data:

```bash
DL=$(mktemp -d)

VER=$(curl -fsSL https://thunderstore.io/api/experimental/package/denikson/BepInExPack_Valheim/ \
  | jq -r '.latest.version_number')
echo "Latest: $VER"

curl -fL -o "$DL/BepInExPack_Valheim.zip" \
  "https://thunderstore.io/package/download/denikson/BepInExPack_Valheim/$VER/"
unzip "$DL/BepInExPack_Valheim.zip" -d "$DL/extracted"
```

Needs `curl`, `jq` and `unzip` (`sudo apt install curl jq unzip`).

Stop the server, then copy the pack's contents into the server directory. `mktemp -d` directories
are private to your user, so copy as yourself (not `sudo -u valheim`) and fix ownership afterwards:

```bash
sudo systemctl stop valheim
sudo cp -r "$DL/extracted/BepInExPack_Valheim/." /home/valheim/server/
sudo chown -R valheim:valheim /home/valheim/server
sudo chmod +x /home/valheim/server/start_server_bepinex.sh
sudo ls -l /home/valheim/server/BepInEx /home/valheim/server/start_server_bepinex.sh
```

(`sudo` is needed even to list `/home/valheim` if it is private to that user.)

## 2. Make the server launch through BepInEx

BepInEx loads through preload environment variables set in `start_server_bepinex.sh`. If you run the
server through your own start script, copy those exports into it, above the line that launches
`valheim_server.x86_64`. Take them from the pack's script rather than from here, since they can
change between pack versions. As of the version this was written against:

```bash
export DOORSTOP_ENABLED=1
export DOORSTOP_TARGET_ASSEMBLY=./BepInEx/core/BepInEx.Preloader.dll
export LD_LIBRARY_PATH="./doorstop_libs:$LD_LIBRARY_PATH"
export LD_PRELOAD="libdoorstop_x64.so:$LD_PRELOAD"
```

Example custom start script (secrets come from the systemd `EnvironmentFile`, not the script):

```bash
#!/bin/bash
cd /home/valheim/server || exit 1

# BepInEx (doorstop) preload
export DOORSTOP_ENABLED=1
export DOORSTOP_TARGET_ASSEMBLY=./BepInEx/core/BepInEx.Preloader.dll
export LD_LIBRARY_PATH="./doorstop_libs:$LD_LIBRARY_PATH"
export LD_PRELOAD="libdoorstop_x64.so:$LD_PRELOAD"

export LD_LIBRARY_PATH="./linux64:$LD_LIBRARY_PATH"
export SteamAppId=892970

exec ./valheim_server.x86_64 -nographics -batchmode \
  -name "$SERVER_NAME" \
  -port 2456 \
  -world "$WORLD_NAME" \
  -password "$SERVER_PASSWORD" \
  -savedir /home/valheim/data \
  -public 0 \
  -crossplay
```

Back up your original script first. If you don't have a custom script, edit the pack's
`start_server_bepinex.sh` with your name, world and password, and start the server with it instead
of `start_server.sh`.

The systemd unit only needs to run the right script, with `WorkingDirectory` set to the server
directory. Keep `KillSignal=SIGINT` so the world saves cleanly on stop. Example:

```ini
[Service]
User=valheim
WorkingDirectory=/home/valheim/server
EnvironmentFile=/etc/valheim.env
ExecStart=/home/valheim/start_myserver.sh
Restart=on-failure
RestartSec=15
KillSignal=SIGINT
TimeoutStopSec=120
NoNewPrivileges=true
```

Start it once and check that BepInEx came up:

```bash
sudo systemctl daemon-reload
sudo systemctl start valheim
journalctl -u valheim -f
sudo ls /home/valheim/server/BepInEx     # config, core, plugins, LogOutput.log
```

## 3. Install the plugin

Build the DLL (see [Build the mod](build.md)) and copy it in:

```bash
sudo mkdir -p /home/valheim/server/BepInEx/plugins
sudo cp FeatherEater/bin/Release/net48/FeatherEater.dll /home/valheim/server/BepInEx/plugins/
sudo chown -R valheim:valheim /home/valheim/server/BepInEx
sudo systemctl restart valheim
```

## 4. Verify

```bash
sudo grep -iE "feathereater|error|exception" /home/valheim/server/BepInEx/LogOutput.log
```

It should contain `FeatherEater 1.0.0 loaded`. A config file is generated at
`BepInEx/config/com.keeganwatkins.feathereater.cfg`; set `StarterFeathers` there (0 disables the
join top-up) and restart the server to apply it.

## Troubleshooting

- **No `BepInEx/plugins` or `LogOutput.log` after start:** the service is still running the old
  script, or `WorkingDirectory` is wrong. Check `systemctl cat valheim`.
- **Permission errors in the log:** files are owned by root. Re-run the `chown -R` from step 1.
- **Server won't start after editing the script:** restore your backup; that returns to vanilla.
- **Broken after a Valheim update:** grab the newest BepInExPack_Valheim and repeat step 1. Your
  custom script and config are not overwritten.
