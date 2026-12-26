using System.ComponentModel;

namespace PoBBridge.Models;

public record PoBBuildFileInfo(string BuildName, DateTime UpdatedAt);

public record PoBBuildCharacterStats(
    int Level,
    int? Life,
    int? Mana,
    int? EnergyShield,
    int? CombinedDPS,
    int? Spirit,
    int? SpiritUnreserved,
    int? Dex,
    int? Str,
    int? Int,
    int? Armour,
    int? Evasion,
    int? DeflectionRating,
    int? FireResist,
    int? FireResistOverCap,
    int? ColdResist,
    int? ColdResistOverCap,
    int? ChaosResist,
    int? ChaosResistOverCap,
    int? LightningResist,
    int? LightningResistOverCap,
    string ClassName,
    string AscendClassName
);

public record ServerInfo(
    DateTime StartTime,
    string? LoadedBuildsFolder,
    Guid MVID,
    string? Version
);

public record BuildsFolder(string? Path, string? Warning, bool IsSamples);

[Description(
    "Generic MCP Response, Data Path is null when using the server info tool as it already contains the loaded folder."
)]
public record McpResponse<T>(bool IsSampleData, string? Warning, string? DataPath, T Data);
