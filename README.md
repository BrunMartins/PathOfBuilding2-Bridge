# PoB Bridge

An MCP server that lets Claude read your Path of Exile 2 characters from [Path of Building](https://github.com/PathOfBuildingCommunity/PathOfBuilding-PoE2) save files, so you don't have to copy and paste your stats.

It runs locally over stdio and only reads your build files. It never changes them.

## Tools

| Tool | What it does |
|---|---|
| `list_builds` | Lists the builds in your builds folder, including subfolders |
| `get_character_stats` | Returns level, class, ascendancy, life, mana, energy shield, DPS, spirit, attributes, defences and resistances for a build |
| `get_server_info` | Shows the start time, build ID, version and builds folder in use, for debugging |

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
| `POB_BUILDS_PATH` | Folder with your Path of Building `.xml` files |

If the variable is missing, or the folder doesn't exist or has no `.xml` files, the server uses the `samples/` folder instead, and `list_builds` marks those builds with `isSample: true`. The repo doesn't include a sample build, so that folder starts out empty.

### Need a build to try it with?

1. Pick one from [PoB Archives](https://pobarchives.com/builds/poe2) and copy its Path of Building link, or the build code itself (the long block of base64 text).
2. In Path of Building, open **Import/Export Build**, paste it and click **Import**.
3. Save the build.

It's now an `.xml` file in your Path of Building builds folder, ready to use with `POB_BUILDS_PATH`. To use it as a sample instead, copy the file to `samples/` and run `dotnet build`.

## Development

Call the server from the terminal, without Claude:

```bash
export POB_BUILDS_PATH="/path/to/your/builds"

./test_mcp.sh                                          # list all tools
./test_mcp.sh list_builds                              # call a tool
./test_mcp.sh get_character_stats buildName=Chayula    # call a tool with arguments
./test_mcp.sh -v list_builds                           # include the server's logs
```

The script builds the project first, so it always tests your latest code.

Claude Desktop keeps running the old version until you restart it. To check which one is running, call `get_server_info` and compare its start time with your last build.

## Roadmap

- [x] Character stats
- [ ] Automated tests
- [ ] Skill gems and supports
- [ ] Equipment
- [ ] Passive tree
- [ ] Read a build from a PoB code, without saving it first
- [ ] One-click install (`.mcpb` bundle on GitHub Releases)

---

This is a fan project. It isn't affiliated with Grinding Gear Games or Path of Building.