namespace PoBBridge.Models;

public record PoBBuildFileInfo(string BuildName, DateTime UpdatedAt, bool IsSample);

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
    string LoadedBuildsFolder,
    bool IsUsingSamples,
    Guid MVID,
    string? Version
);
