using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using PoBBridge.Models;
using PoBBridge.Services;

namespace PoBBridge.Tools;

[McpServerToolType]
public static class PoBBuildTool
{
    [
        McpServerTool,
        Description("Provides a list of all the available builds in the loaded builds directory")
    ]
    public static McpResponse<PoBBuildFileInfo[]> ListBuilds(PoBBuildService service)
    {
        try
        {
            return service.ListBuilds();
        }
        catch (Exception ex) when (ex is not McpException)
        {
            throw new McpException($"{ex.GetType().Name}: {ex.Message}", ex);
        }
    }

    [
        McpServerTool,
        Description(
            "Provides relevant character stats for the given build name. Null as a stat value means PoB has no available data for that stat."
        )
    ]
    public static McpResponse<PoBBuildCharacterStats> GetCharacterStats(
        PoBBuildService service,
        [Description(
            "The build name to get the stats from. Exact build names can be listed via list_builds"
        )]
            string buildName
    )
    {
        try
        {
            return service.GetCharacterStats(buildName);
        }
        catch (Exception ex) when (ex is not McpException)
        {
            throw new McpException($"{ex.GetType().Name}: {ex.Message}", ex);
        }
    }

    [
        McpServerTool,
        Description(
            "Provides debug server info such as MVID, Version, StartTime, and some service data"
        )
    ]
    public static McpResponse<ServerInfo> GetServerInfo(PoBBuildService service) =>
        service.GetServerInfo();
}
