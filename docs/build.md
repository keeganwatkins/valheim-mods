# Build the mod

The output is a single `FeatherEater.dll` that works on both the server and clients, so it only
needs to be built once.

## Requirements

- **.NET SDK**, 6 or newer. The project targets `net48`, but the .NET Framework reference
  assemblies come from NuGet, so no Mono or Windows is needed.
  - Ubuntu 26.04: `sudo apt install dotnet-sdk-10.0` (check `apt search dotnet-sdk` for the
    package name on other releases).
  - Windows: `winget install Microsoft.DotNet.SDK.8`
- **Valheim's `Managed` DLLs** (`assembly_valheim.dll`, `assembly_utils.dll` and the UnityEngine
  ones). They come from a client install (`valheim_Data/Managed`) or a dedicated server install
  (`valheim_server_Data/Managed`). These are not redistributable, so they are not in the repo.
- **Internet access** for the first build. `BepInEx.Core` is restored from BepInEx's own NuGet
  feed (<https://nuget.bepinex.dev/v3/index.json>, already configured in the csproj), not
  nuget.org.

## Get the source

```bash
git clone https://github.com/keeganwatkins/valheim-mods.git
cd valheim-mods
```

## Build

Point the build at a Valheim install:

```bash
dotnet build FeatherEater -c Release -p:ValheimDir="/path/to/Valheim"
```

`ValheimDir` is the install root. The build looks for `valheim_Data/Managed` first, then
`valheim_server_Data/Managed`. Typical Windows path:
`C:\Program Files (x86)\Steam\steamapps\common\Valheim`.

Or point straight at a `Managed` folder:

```bash
dotnet build FeatherEater -c Release -p:ValheimData="/path/to/Managed"
```

Use this when the install directory isn't readable by your user. For example, a server running as
a dedicated service account can have a private home directory. Copy the folder first:

```bash
sudo cp -r /home/valheim/server/valheim_server_Data/Managed ~/valheim-managed
sudo chown -R "$USER": ~/valheim-managed
dotnet build FeatherEater -c Release -p:ValheimData="$HOME/valheim-managed"
```

The result is `FeatherEater/bin/Release/net48/FeatherEater.dll`.

## Install the result

- [Install the client mod](install-client.md)
- [Install the server mod](install-server.md)
