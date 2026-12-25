#!/usr/bin/env bash
# Build the server and call it through the MCP Inspector CLI.
#
#   ./mcp.sh                       list all tools
#   ./mcp.sh list_builds           call a tool
#   ./mcp.sh echo message="hello"  call a tool with name=value arguments
#   ./mcp.sh -v list_builds        same, showing the server's info logs
#
# Set POB_BUILDS_PATH to use your real builds; otherwise the samples are used.
set -euo pipefail

verbose=false
if [[ "${1:-}" == "-v" ]]; then
  verbose=true
  shift
fi

root="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
server="$root/bin/Debug/net10.0/PoBBridge"

# Build output goes to stderr so stdout stays clean JSON (e.g. for jq).
dotnet build "$root/PoBBridge.csproj" --nologo -v quiet >&2

cmd=(npx -y @modelcontextprotocol/inspector --cli)

# Hide the server's info logs; warnings and errors still show.
if [[ "$verbose" == false ]]; then
  cmd+=(-e "Logging__LogLevel__Default=Warning")
fi

if [[ -n "${POB_BUILDS_PATH:-}" ]]; then
  [[ -d "$POB_BUILDS_PATH" ]] || echo "warning: POB_BUILDS_PATH is not a folder: $POB_BUILDS_PATH" >&2
  cmd+=(-e "POB_BUILDS_PATH=$POB_BUILDS_PATH")
else
  echo "note: POB_BUILDS_PATH is not set, using samples" >&2
fi

cmd+=("$server")

if [[ $# -eq 0 ]]; then
  cmd+=(--method tools/list)
else
  cmd+=(--method tools/call --tool-name "$1")
  shift
  for arg in "$@"; do
    cmd+=(--tool-arg "$arg")
  done
fi

exec "${cmd[@]}"