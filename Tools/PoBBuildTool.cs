using System.ComponentModel;
using System.Net.NetworkInformation;
using System.Xml;
using System.Xml.Linq;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using Poe2Mcp.Models;
using Poe2Mcp.Services;

namespace Poe2Mcp.Tools;

[McpServerToolType]
public static class PoBBuildTool
{
    [McpServerTool, Description("Lists all builds available in the build directory")]
    public static PoBBuildFileInfo[] ListBuilds(PoBBuildService service) => service.ListBuilds();

    [McpServerTool, Description("Gets relevant character stats for the given build name")]
    public static PoBBuildCharacterStats GetCharacterStats(
        PoBBuildService service,
        string buildName
    )
    {
        try
        {
            return service.GetCharacterStats(buildName);
        }
        catch (Exception ex) when (ex is not McpException)
        {
            throw new McpException($"{ex.GetType().Name}: {ex.Message}");
        }
    }

    [McpServerTool, Description("Gets server info")]
    public static ServerInfo GetServerInfo(PoBBuildService service) => service.GetServerInfo();
}
