using HearthfireDollsQuestMarkers.Verification;

namespace HearthfireDollsQuestMarkers.Tests;

/// <summary>The versioned mod folder is the one its verification report vouches for.</summary>
public sealed class PublishedModTests
{
    private static readonly Workspace Repository = Workspace.Locate();
    private static readonly string Report = File.ReadAllText(Repository.VerificationReport);

    [Fact]
    public void DistHoldsExactlyTheVerifiedFiles()
    {
        var files = CommittedReport.VerifiedFiles(Report, Repository.DistDirectory);

        Assert.Equal(ModLayout.Files, files.Select(f => f.RelativePath));
    }

    [Theory]
    [InlineData("Résultat : 1", "Résultat : ")]
    [InlineData(ModInfo.Name + " " + ModInfo.Version, ModInfo.Name + " 0.9.0")]
    [InlineData("| `HearthfireDollsQuestMarkers.esp` |", "| `Renamed.esp` |")]
    public void AReportThatDoesNotVouchForDistIsRefused(string original, string replacement)
    {
        var report = Report.Replace(original, replacement, StringComparison.Ordinal);

        Assert.NotEqual(Report, report);
        Assert.Throws<ModException>(() => CommittedReport.VerifiedFiles(report, Repository.DistDirectory));
    }
}
