using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using ModelContextProtocol;
using PoBBridge.Models;

namespace PoBBridge.Services;

public class PoBBuildService(BuildsFolder folderInfo)
{
    private readonly BuildsFolder _buildsFolderInfo = folderInfo;

    private static IEnumerable<string> GetAvailableBuildFiles(string path) =>
        Directory.EnumerateFiles(path, "*.xml", SearchOption.AllDirectories);

    private string? FindBuildFile(string buildName)
    {
        if (string.IsNullOrWhiteSpace(_buildsFolderInfo.Path))
            throw new McpException(
                "No builds folder set. Set POB_BUILDS_PATH to your Path of Building builds folder, or POB_USE_SAMPLES=true to try the samples."
            );

        var files = GetAvailableBuildFiles(_buildsFolderInfo.Path);

        return files.FirstOrDefault(filePath =>
            Path.GetFileNameWithoutExtension(filePath) == buildName
        );
    }

    public McpResponse<PoBBuildFileInfo[]> ListBuilds()
    {
        if (string.IsNullOrWhiteSpace(_buildsFolderInfo.Path))
            throw new McpException(
                "No builds folder set. Set POB_BUILDS_PATH to your Path of Building builds folder, or POB_USE_SAMPLES=true to try the samples."
            );

        return new McpResponse<PoBBuildFileInfo[]>(
            _buildsFolderInfo.IsSamples,
            _buildsFolderInfo.Warning,
            _buildsFolderInfo.Path,
            [
                .. GetAvailableBuildFiles(_buildsFolderInfo.Path)
                    .Select(
                        (fileName) =>
                            new PoBBuildFileInfo(
                                Path.GetFileNameWithoutExtension(fileName),
                                File.GetLastWriteTime(fileName)
                            )
                    ),
            ]
        );
    }

    public McpResponse<PoBBuildCharacterStats> GetCharacterStats(string buildName)
    {
        var buildFilePath = FindBuildFile(buildName)
            ?? throw new McpException($"Cannot find the build {buildName}. Please check for typos");

        XDocument doc;
        try
        {
            doc = XDocument.Load(buildFilePath);
        }
        catch (XmlException ex)
        {
            throw new McpException(
                $"The {buildName} build file is either not an XML file or its contents are malformed.",
                ex
            );
        }

        var build = doc.Root?.Element("Build")
            ?? throw new McpException("Could not load the Build element");

        if (!int.TryParse(build?.Attribute("level")?.Value, out int level))
            throw new McpException("Could not determine character level.");

        var ascendancy = build?.Attribute("ascendClassName")?.Value
            ?? throw new McpException("Could not determine character ascendancy.");

        var className = build?.Attribute("className")?.Value
            ?? throw new McpException("Could not determine character class.");

        Dictionary<string, string> dict = [];
        foreach (var playerStat in build.Elements("PlayerStat"))
        {
            dict[playerStat.Attribute("stat")!.Value] = playerStat.Attribute("value")!.Value;
        }

        int? Get(string name)
        {
            if (!dict.TryGetValue(name, out var text))
                return null; // not in the file

            return
                double.TryParse(text, CultureInfo.InvariantCulture, out var number)
                && double.IsFinite(number)
                ? (int)Math.Round(number)
                : null; // e.g. "inf"
        }

        return new McpResponse<PoBBuildCharacterStats>(
            _buildsFolderInfo.IsSamples,
            _buildsFolderInfo.Warning,
            buildFilePath,
            new PoBBuildCharacterStats(
                Level: level,
                Life: Get("Life"),
                Mana: Get("Mana"),
                EnergyShield: Get("EnergyShield"),
                CombinedDPS: Get("CombinedDPS"),
                Spirit: Get("Spirit"),
                SpiritUnreserved: Get("SpiritUnreserved"),
                Dex: Get("Dex"),
                Str: Get("Str"),
                Int: Get("Int"),
                Armour: Get("Armour"),
                Evasion: Get("Evasion"),
                DeflectionRating: Get("DeflectionRating"),
                FireResist: Get("FireResist"),
                FireResistOverCap: Get("FireResistOverCap"),
                ColdResist: Get("ColdResist"),
                ColdResistOverCap: Get("ColdResistOverCap"),
                ChaosResist: Get("ChaosResist"),
                ChaosResistOverCap: Get("ChaosResistOverCap"),
                LightningResist: Get("LightningResist"),
                LightningResistOverCap: Get("LightningResistOverCap"),
                ClassName: className,
                AscendClassName: ascendancy
            )
        );
    }

    public McpResponse<ServerInfo> GetServerInfo()
    {
        return new McpResponse<ServerInfo>(
            _buildsFolderInfo.IsSamples,
            _buildsFolderInfo.Warning,
            null,
            new ServerInfo(
                Process.GetCurrentProcess().StartTime,
                _buildsFolderInfo.Path,
                typeof(PoBBuildService).Assembly.ManifestModule.ModuleVersionId,
                typeof(PoBBuildService)
                    .Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                    ?.InformationalVersion
            )
        );
    }
}
