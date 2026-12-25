using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Xml.Linq;
using ModelContextProtocol;
using PoBBridge.Models;

namespace PoBBridge.Services;

public class PoBBuildService
{
    private readonly string _buildsPath;
    private readonly bool _isSamplesFolder;

    public PoBBuildService()
    {
        (_buildsPath, _isSamplesFolder) = GetBuildsPath();
    }

    private static IEnumerable<string> GetAvailableBuildFiles(string path) =>
        Directory.EnumerateFiles(path, "*.xml", SearchOption.AllDirectories);

    private static (string, bool) GetBuildsPath()
    {
        var path = Environment.GetEnvironmentVariable("POB_BUILDS_PATH");

        if (path is not null && Directory.Exists(path) && GetAvailableBuildFiles(path).Any())
        {
            return (path, false);
        }

        return (Path.Combine(AppContext.BaseDirectory, "samples"), true);
    }

    public PoBBuildFileInfo[] ListBuilds()
    {
        return
        [
            .. GetAvailableBuildFiles(_buildsPath)
                .Select(
                    (fileName) =>
                        new PoBBuildFileInfo(
                            Path.GetFileNameWithoutExtension(fileName),
                            File.GetLastWriteTime(fileName),
                            _isSamplesFolder
                        )
                ),
        ];
    }

    private string? FindBuildFile(string buildName)
    {
        var files = GetAvailableBuildFiles(_buildsPath);

        return files.FirstOrDefault(filePath =>
            Path.GetFileNameWithoutExtension(filePath) == buildName
        );
    }

    public PoBBuildCharacterStats GetCharacterStats(string buildName)
    {
        var buildFilePath = FindBuildFile(buildName)
            ?? throw new McpException($"Cannot find the build {buildName}. Please check for typos");
        var doc = XDocument.Load(buildFilePath);
        var build = doc.Root?.Element("Build")
            ?? throw new McpException("Could not load the Build element");
        var level = build.Attribute("level")?.Value
            ?? throw new McpException("Could not determine character level.");
        var ascendancy = build.Attribute("ascendClassName")?.Value
            ?? throw new McpException("Could not determine character ascendancy.");
        var className = build.Attribute("className")?.Value
            ?? throw new McpException("Could not determine character class.");

        var dict = build
            .Elements("PlayerStat")
            .ToDictionary(b => b.Attribute("stat")!.Value, b => b.Attribute("value")!.Value);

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

        return new PoBBuildCharacterStats(
            Level: int.Parse(level),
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
        );
    }

    public ServerInfo GetServerInfo()
    {
        return new ServerInfo(
            Process.GetCurrentProcess().StartTime,
            _buildsPath,
            _isSamplesFolder,
            typeof(PoBBuildService).Assembly.ManifestModule.ModuleVersionId,
            typeof(PoBBuildService)
                .Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion
        );
    }
}
