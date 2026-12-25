#!/usr/bin/env bash
# Build the server and call it through the MCP Inspector CLI.
#
#   ./test_mcp.sh                  list all tools
#   ./test_mcp.sh list_builds      call a tool
#   ./test_mcp.sh get_character_stats buildName=Chayula
#                                  call a tool with name=value arguments
#   ./test_mcp.sh -v list_builds   same, showing the server's info logs
#
# Set POB_BUILDS_PATH to use your real builds, or POB_USE_SAMPLES=true to use the
# samples. If both are set, the samples are used.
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
fi

if [[ -n "${POB_USE_SAMPLES:-}" ]]; then
  cmd+=(-e "POB_USE_SAMPLES=$POB_USE_SAMPLES")
fi

if [[ -z "${POB_BUILDS_PATH:-}" && -z "${POB_USE_SAMPLES:-}" ]]; then
  echo "note: neither POB_BUILDS_PATH nor POB_USE_SAMPLES is set" >&2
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