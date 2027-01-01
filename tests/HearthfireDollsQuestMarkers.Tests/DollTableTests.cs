using HearthfireDollsQuestMarkers.Dolls;

namespace HearthfireDollsQuestMarkers.Tests;

public sealed class DollTableTests
{
    private static readonly string Shipped = File.ReadAllText(Workspace.Locate().DollTable);

    [Fact]
    public void ShippedTableHoldsElevenQuestsOfThreeOrFourDolls()
    {
        var table = DollTable.Parse(Shipped);

        Assert.Equal(DollTable.DollCount, table.Dolls.Count);
        Assert.Equal(DollTable.ThemeCount, table.Themes.Count);
        Assert.All(table.Themes, theme => Assert.InRange(table.Of(theme).Count(), DollTable.MinDollsPerTheme, DollTable.MaxDollsPerTheme));
        Assert.Equal([0, 4, 8, 12, 16, 20, 24, 28, 32, 35, 38, 41], table.FirstDolls);
    }

    /// <summary>A save stores the progress by rank and FormID: this order is frozen.</summary>
    [Fact]
    public void OrderOfTheQuestsIsFrozen()
    {
        Assert.Equal(
            ["voice", "war", "shadows", "magic", "armor", "trades", "peoples", "mysteries", "west", "south", "north"],
            DollTable.Parse(Shipped).Themes);
    }

    [Theory]
    [InlineData("voice,2,graybeard,BYOHGraybeardDoll,00081C", "voice,2,graybeard,BYOHGraybeardDoll,000D64", "en double")]
    [InlineData("voice,2,graybeard", "voice,2,dragonborn", "en double")]
    [InlineData("High Hrothgar,1094DA", "High Hrothgar,1094DD", "en double")]
    [InlineData("voice,2,graybeard", "voice,3,graybeard", "rangs")]
    [InlineData("voice,2,graybeard", "north,2,graybeard", "se suivre")]
    [InlineData("voice,4,dragonplate", "war,1,dragonplate", "rangs")]
    [InlineData("voice,2,graybeard", "voice,two,graybeard", "illisible")]
    [InlineData("theme,slot", "slot,theme", "en-tête")]
    public void RefusesAnInconsistentTable(string original, string replacement, string reason)
    {
        var table = Shipped.Replace(original, replacement, StringComparison.Ordinal);

        Assert.NotEqual(Shipped, table);
        Assert.Contains(reason, Assert.Throws<ModException>(() => DollTable.Parse(table)).Message, StringComparison.Ordinal);
    }
}
