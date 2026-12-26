# valheim-mods

## FeatherEater

BepInEx plugin, one DLL for client and server.

- **Eating feathers:** double-click (or hotbar-use) a Feather. One is removed; no damage, no food slot, no stats.
- **Starter feathers:** on every join, a player is topped up to `StarterFeathers` (default 5).
  Someone with 3 gets 2 more; someone with 5 or more gets nothing. Applied once per join, not on
  respawn after death.

### Install

- [Install the client mod](docs/install-client.md) (Windows, Steam)
- [Install the server mod](docs/install-server.md) (Ubuntu dedicated server)

Both guides include installing BepInEx (BepInExPack_Valheim).

### Compatibility

- Client has the mod, server doesn't: eating works, no starter feathers.
- Server has the mod, client doesn't: nothing happens for that client (the server only replies to
  clients that say hello, so vanilla clients are never sent anything). No version check, no kick.
- Both: full behavior. Config lives in `BepInEx/config/com.keeganwatkins.feathereater.cfg` on the server.

### Build

See [Build the mod](docs/build.md). The same `FeatherEater.dll` works on the server and clients.
