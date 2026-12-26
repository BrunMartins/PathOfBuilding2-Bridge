# PoB Bridge

[![Tests](https://github.com/BrunMartins/PathOfBuilding2-Bridge/actions/workflows/tests.yml/badge.svg)](https://github.com/BrunMartins/PathOfBuilding2-Bridge/actions/workflows/tests.yml)
[![Coverage](https://raw.githubusercontent.com/BrunMartins/PathOfBuilding2-Bridge/badges/coverage.svg)](https://github.com/BrunMartins/PathOfBuilding2-Bridge/tree/badges)

An MCP server that lets Claude read your Path of Exile 2 characters from [Path of Building](https://github.com/PathOfBuildingCommunity/PathOfBuilding-PoE2) save files, so you don't have to copy and paste your stats.

Could Claude just read the files? Sure, but in the future I'm planning to be able to fetch this data from an API instead of using Path of Building as a middleman.

It runs locally over stdio and only reads your build files. It never changes them.

## Tools

| Tool | What it does |
|---|---|
| `list_builds` | Lists the builds in your builds folder, including subfolders |
| `get_character_stats` | Returns level, class, ascendancy, life, mana, energy shield, DPS, spirit, attributes, defences and resistances for a build |
| `get_server_info` | Shows the start time, build ID, version and builds folder in use, for debugging |

Every tool returns the same fields around its data:

| Field | Meaning |
|---|---|
| `isSampleData` | `true` when the data comes from the samples, not your own builds |
| `warning` | Something Claude should know about the setup, or `null` |
| `dataPath` | The file or folder the data came from |
| `data` | The result |

A stat is `null` when Path of Building has no usable number for it. Stats are only as recent as your last save in Path of Building.

## Requirements

- .NET 10 SDK
- Path of Building for PoE2, with at least one saved build
- Node.js, only for the test script

## Setup

Build the server:

```bash
dotnet build
```

Then add it to your Claude Desktop config (`claude_desktop_config.json`), using full paths:

```json
{
  "mcpServers": {
    "poe2": {
      "command": "/path/to/PoBBridge/bin/Debug/net10.0/PoBBridge",
      "env": {
        "POB_BUILDS_PATH": "/path/to/your/builds"
      }
    }
  }
}
```

Fully quit and reopen Claude Desktop, then ask something like "What are the resistances on my Chayula build?"

## Configuration

| Variable | Description |
|---|---|
| `POB_BUILDS_PATH` | Folder with your Path of Building `.xml` files. Subfolders are included |
| `POB_USE_SAMPLES` | Set to `true` or `1` to use the `samples/` folder instead of your own builds |

If both are set, the samples win and `warning` says so. If neither is set, the server still starts, but the build tools return an error that explains what to set.

The repo doesn't include a sample build, so `samples/` starts out empty.

### Need a build to try it with?

1. Pick one from [PoB Archives](https://pobarchives.com/builds/poe2) and copy its Path of Building link, or the build code itself (the long block of base64 text).
2. In Path of Building, open **Import/Export Build**, paste it and click **Import**.
3. Save the build.

It's now an `.xml` file in your Path of Building builds folder, ready to use with `POB_BUILDS_PATH`. To use it as a sample instead, copy the file to `samples/`, run `dotnet build` and set `POB_USE_SAMPLES` to `true`.

## Troubleshooting

**Claude Desktop says "Connection closed", or the tools don't show up**

Check that `command` in your config is the full path to the built program, and that the file exists:

```bash
ls -l /path/to/PoBBridge/bin/Debug/net10.0/PoBBridge
```

If it doesn't, run `dotnet build`. After changing the config or rebuilding, fully quit and reopen Claude Desktop.

**"No builds folder set"**

The server didn't get `POB_BUILDS_PATH`. Check that it's in the `env` part of your config and spelled correctly.

**The list of builds is empty, or the folder can't be found**

Ask Claude to call `get_server_info` and look at `loadedBuildsFolder`. It should be the folder where Path of Building saves your builds.

**You see samples instead of your builds**

Remove `POB_USE_SAMPLES` from your config, then restart Claude Desktop.

**A build isn't found**

Names must match exactly, including capital letters. Use `list_builds` to see them.

## Development

Call the server from the terminal, without Claude:

```bash
export POB_BUILDS_PATH="/path/to/your/builds"

./test_mcp.sh                                          # list all tools
./test_mcp.sh list_builds                              # call a tool
./test_mcp.sh get_character_stats buildName=Chayula    # call a tool with arguments
./test_mcp.sh -v list_builds                           # include the server's logs
```

The script builds the project first, so it always tests your latest code. Add `POB_USE_SAMPLES=true` in front to use the samples.

Run the automated tests:

```bash
dotnet test PoBBridge.Tests
```

They create their own build files, so you don't need any builds of your own.

Claude Desktop keeps running the old version until you restart it. To check which one is running, call `get_server_info` and compare its start time with your last build.

## Roadmap

- [x] Character stats
- [x] Automated tests
- [ ] Skill gems and supports
- [ ] Equipment
- [ ] Passive tree
- [ ] Read a build from a PoB code, without saving it first
- [ ] One-click install (`.mcpb` bundle on GitHub Releases)

---

This is a fan project. It isn't affiliated with Grinding Gear Games or Path of Building.