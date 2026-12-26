using ModelContextProtocol;
using PoBBridge.Models;
using PoBBridge.Services;

namespace PoBBridge.Tests;

public class Service : IDisposable
{
    private const string TestBuild = """
        <PathOfBuilding2>
          <Build level="92" className="Mercenary" ascendClassName="Gemling Legionnaire">
            <PlayerStat stat="Life" value="3190"/>
            <PlayerStat stat="CombinedDPS" value="14207.389753617"/>
            <PlayerStat stat="SpiritUnreserved" value="-48"/>
          </Build>
        </PathOfBuilding2>
        """;

    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;
    private readonly string _emptyFolder = Directory.CreateTempSubdirectory("empty_").FullName;

    private readonly string _testBuildName = "TestBuild";
    private readonly DateTime _testBuildLastTouched;

    public Service()
    {
        string filePath = Path.Combine(_folder, $"{_testBuildName}.xml");
        File.WriteAllText(filePath, TestBuild);
        _testBuildLastTouched = File.GetLastWriteTime(filePath);

        // Not a build, should never appear in output results.
        File.WriteAllText(Path.Combine(_folder, "notes.txt"), "");
    }

    public void Dispose()
    {
        Directory.Delete(_folder, recursive: true);
        Directory.Delete(_emptyFolder, recursive: true);
    }

    private void WriteBuildFile(string name, string xml, string? folder = null)
    {
        File.WriteAllText(
            Path.Combine(folder ?? _folder, name.Contains(".xml") ? name : $"{name}.xml"),
            xml
        );
    }

    // List Builds
    [Fact]
    public void ListBuilds_NoFolder_Throws()
    {
        var buildService = new PoBBuildService(new BuildsFolder(null, null, false));

        var ex = Assert.Throws<McpException>(buildService.ListBuilds);

        Assert.Contains("POB_BUILDS_PATH", ex.Message);
    }

    [Fact]
    public void ListBuilds_ExistingFolder_ReturnsListWithOneItem()
    {
        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        PoBBuildFileInfo testBuild = Assert.Single(buildService.ListBuilds().Data);
        Assert.Equal(new PoBBuildFileInfo(_testBuildName, _testBuildLastTouched), testBuild);
    }

    [Fact]
    public void ListBuilds_ExistingFolder_ReturnsListWithTwoItems()
    {
        string subfolder = Directory.CreateDirectory(Path.Combine(_folder, "secondDir")).FullName;
        string filePath = Path.Combine(subfolder, "SecondTestBuild.xml");
        File.WriteAllText(filePath, TestBuild);
        DateTime secondFileLastTouched = File.GetLastWriteTime(filePath);

        PoBBuildFileInfo[] expectation =
        [
            new PoBBuildFileInfo("SecondTestBuild", secondFileLastTouched),
            new PoBBuildFileInfo(_testBuildName, _testBuildLastTouched),
        ];

        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        PoBBuildFileInfo[] buildList = buildService.ListBuilds().Data;
        Assert.Equal(2, buildList.Length);
        Assert.Equal(expectation, buildList.OrderBy(b => b.BuildName));
    }

    [Fact]
    public void ListBuilds_ExistingEmptyFolder_ReturnsEmptyList()
    {
        var buildService = new PoBBuildService(new BuildsFolder(_emptyFolder, null, false));

        Assert.Empty(buildService.ListBuilds().Data);
    }

    [Fact]
    public void ListBuilds_WithSamplesAndWarning_ReturnsMcpResponseWithMatchingData()
    {
        var buildService = new PoBBuildService(new BuildsFolder(_folder, "some warning", true));

        McpResponse<PoBBuildFileInfo[]> res = buildService.ListBuilds();
        Assert.True(res.IsSampleData);
        Assert.Equal("some warning", res.Warning);
        Assert.Equal(_folder, res.DataPath);
    }

    [Fact]
    public void ListBuilds_NonExistingDirectory_Throws()
    {
        var buildService = new PoBBuildService(new BuildsFolder("/non/existing/dir", null, false));

        Assert.Throws<DirectoryNotFoundException>(buildService.ListBuilds);
    }

    // Get Server Info
    [Fact]
    public void GetServerInfo_NoFolder_ReturnsNullFolder()
    {
        var buildService = new PoBBuildService(new BuildsFolder(null, null, false));

        McpResponse<ServerInfo> result = buildService.GetServerInfo();

        Assert.Null(result.Data.LoadedBuildsFolder);
        Assert.Null(result.Warning);
        Assert.False(result.IsSampleData);
        Assert.Null(result.DataPath);
    }

    [Fact]
    public void GetServerInfo_WithSamplesAndWarning_ReturnsFolderInfo()
    {
        var buildService = new PoBBuildService(new BuildsFolder(_folder, "some warning", true));

        McpResponse<ServerInfo> res = buildService.GetServerInfo();

        Assert.Equal(_folder, res.Data.LoadedBuildsFolder);
        Assert.Equal("some warning", res.Warning);
        Assert.True(res.IsSampleData);
        Assert.NotEqual(Guid.Empty, res.Data.MVID);
        Assert.Null(res.DataPath);
    }

    // Get Character Stats
    [Fact]
    public void GetCharacterStats_NoFolder_Throws()
    {
        var buildService = new PoBBuildService(new BuildsFolder(null, null, false));

        var ex = Assert.Throws<McpException>(() => buildService.GetCharacterStats("build"));

        Assert.Contains("POB_BUILDS_PATH", ex.Message);
    }

    [Fact]
    public void GetCharacterStats_WithSamplesAndWarning_ReturnsBoth()
    {
        var buildService = new PoBBuildService(new BuildsFolder(_folder, "some warning", true));

        McpResponse<PoBBuildCharacterStats> res = buildService.GetCharacterStats(_testBuildName);

        Assert.True(res.IsSampleData);
        Assert.Equal("some warning", res.Warning);
        Assert.Equal(Path.Combine(_folder, $"{_testBuildName}.xml"), res.DataPath);
    }

    [Fact]
    public void GetCharacterStats_ExistingBuild_ReturnsStats()
    {
        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        PoBBuildCharacterStats buildStats = buildService.GetCharacterStats(_testBuildName).Data;
        Assert.Equal("Gemling Legionnaire", buildStats.AscendClassName);
        Assert.Equal("Mercenary", buildStats.ClassName);
        Assert.Equal(92, buildStats.Level);
        Assert.Equal(3190, buildStats.Life);
        Assert.Equal(14207, buildStats.CombinedDPS);
        Assert.Equal(-48, buildStats.SpiritUnreserved);
    }

    [Fact]
    public void GetCharacterStats_StatNotInFile_ReturnsNull()
    {
        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        PoBBuildCharacterStats buildStats = buildService.GetCharacterStats(_testBuildName).Data;
        Assert.Null(buildStats.Mana);
    }

    [Fact]
    public void GetCharacterStats_InvalidBuildName_Throws()
    {
        string buildName = "NonExistantBuild";
        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        McpException ex = Assert.Throws<McpException>(() =>
            buildService.GetCharacterStats(buildName)
        );

        Assert.Contains(buildName, ex.Message);
    }

    [Fact]
    public void GetCharacterStats_FullPathAsName_Throws()
    {
        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        Assert.Throws<McpException>(() =>
            buildService.GetCharacterStats(Path.Combine(_folder, _testBuildName))
        );
    }

    [Theory]
    [InlineData("3190", 3190)]
    [InlineData("inf", null)]
    [InlineData("-inf", null)]
    [InlineData("nan", null)]
    [InlineData("abc", null)]
    public void GetCharacterStats_LifeValue_IsParsed(string value, int? expectation)
    {
        string fileContent = $"""
            <PathOfBuilding2>
              <Build level="92" className="Mercenary" ascendClassName="Gemling Legionnaire">
                <PlayerStat stat="Life" value="{value}"/>
                <PlayerStat stat="CombinedDPS" value="14207.389753617"/>
                <PlayerStat stat="SpiritUnreserved" value="-48"/>
              </Build>
            </PathOfBuilding2>
            """;
        string buildName = "ParsingBuild";
        WriteBuildFile(buildName, fileContent);

        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        PoBBuildCharacterStats buildStats = buildService.GetCharacterStats(buildName).Data;

        Assert.Equal(expectation, buildStats.Life);
    }

    [Fact]
    public void GetCharacterStats_NoBuildElement_Throws()
    {
        string fileContent = $"""
            <PathOfBuilding2>
              
            </PathOfBuilding2>
            """;
        string buildName = "NoBuildElement";
        WriteBuildFile(buildName, fileContent);

        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        McpException ex = Assert.Throws<McpException>(() =>
            buildService.GetCharacterStats(buildName)
        );

        Assert.Contains("Build element", ex.Message);
    }

    [Fact]
    public void GetCharacterStats_NoCharacterLevel_Throws()
    {
        string fileContent = """
            <PathOfBuilding2>
              <Build className="Mercenary" ascendClassName="Gemling Legionnaire">
                <PlayerStat stat="Life" value="3190"/>
                <PlayerStat stat="CombinedDPS" value="14207.389753617"/>
                <PlayerStat stat="SpiritUnreserved" value="-48"/>
              </Build>
            </PathOfBuilding2>
            """;
        string buildName = "NoCharacterLevel";
        WriteBuildFile(buildName, fileContent);

        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        McpException ex = Assert.Throws<McpException>(() =>
            buildService.GetCharacterStats(buildName)
        );

        Assert.Contains("character level", ex.Message);
    }

    [Fact]
    public void GetCharacterStats_NoCharacterAscendancy_Throws()
    {
        string fileContent = """
            <PathOfBuilding2>
              <Build level="92" className="Mercenary">
                <PlayerStat stat="Life" value="3190"/>
                <PlayerStat stat="CombinedDPS" value="14207.389753617"/>
                <PlayerStat stat="SpiritUnreserved" value="-48"/>
              </Build>
            </PathOfBuilding2>
            """;
        string buildName = "NoCharacterAscendancy";
        WriteBuildFile(buildName, fileContent);

        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        McpException ex = Assert.Throws<McpException>(() =>
            buildService.GetCharacterStats(buildName)
        );

        Assert.Contains("character ascendancy", ex.Message);
    }

    [Fact]
    public void GetCharacterStats_NoCharacterClass_Throws()
    {
        string fileContent = """
            <PathOfBuilding2>
              <Build level="92" ascendClassName="Gemling Legionnaire">
                <PlayerStat stat="Life" value="3190"/>
                <PlayerStat stat="CombinedDPS" value="14207.389753617"/>
                <PlayerStat stat="SpiritUnreserved" value="-48"/>
              </Build>
            </PathOfBuilding2>
            """;
        string buildName = "NoCharacterClass";
        WriteBuildFile(buildName, fileContent);

        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        McpException ex = Assert.Throws<McpException>(() =>
            buildService.GetCharacterStats(buildName)
        );

        Assert.Contains("character class", ex.Message);
    }

    [Fact]
    public void GetCharacterStats_EmptyBuildFile_Throws()
    {
        string buildName = "Empty File";
        WriteBuildFile(buildName, "");

        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        McpException ex = Assert.Throws<McpException>(() =>
            buildService.GetCharacterStats(buildName)
        );

        Assert.Contains("malformed", ex.Message);
    }

    [Fact]
    public void GetCharacterStats_BuildInSubfolder_ReturnsStats()
    {
        string buildName = "SecondTestBuild";
        string subfolder = Directory.CreateDirectory(Path.Combine(_folder, "secondDir")).FullName;

        WriteBuildFile(buildName, TestBuild, subfolder);

        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        McpResponse<PoBBuildCharacterStats> buildStatResponse = buildService.GetCharacterStats(
            buildName
        );
        PoBBuildCharacterStats buildStats = buildStatResponse.Data;

        Assert.Equal(Path.Combine(subfolder, $"{buildName}.xml"), buildStatResponse.DataPath);
        Assert.Equal("Gemling Legionnaire", buildStats.AscendClassName);
        Assert.Equal("Mercenary", buildStats.ClassName);
        Assert.Equal(92, buildStats.Level);
        Assert.Equal(3190, buildStats.Life);
        Assert.Equal(14207, buildStats.CombinedDPS);
        Assert.Equal(-48, buildStats.SpiritUnreserved);
    }

    [Fact]
    public void GetCharacterStats_RepeatedStat_LastValueWins()
    {
        string fileContent = """
            <PathOfBuilding2>
              <Build level="92" className="Mercenary" ascendClassName="Gemling Legionnaire">
                <PlayerStat stat="Life" value="3190"/>
                <PlayerStat stat="Life" value="18000"/>
              </Build>
            </PathOfBuilding2>
            """;
        string buildName = "RepeatedStat";
        WriteBuildFile(buildName, fileContent);

        var buildService = new PoBBuildService(new BuildsFolder(_folder, null, false));

        PoBBuildCharacterStats buildStats = buildService.GetCharacterStats(buildName).Data;

        Assert.Equal(18000, buildStats.Life);
    }
}
