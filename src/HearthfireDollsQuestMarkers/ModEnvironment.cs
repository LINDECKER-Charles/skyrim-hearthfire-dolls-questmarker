using HearthfireDollsQuestMarkers.Dolls;
using HearthfireDollsQuestMarkers.Game;
using HearthfireDollsQuestMarkers.Mo2;

namespace HearthfireDollsQuestMarkers;

/// <summary>What the build reads on this machine: the game, and every <c>AdditionalHearthfireDolls.esp</c> MO2 provides.</summary>
/// <param name="DollMods">The original and its translations: all must match the doll table.</param>
internal sealed record ModEnvironment(Mo2Instance Mo2, GameInstallation Game, IReadOnlyList<string> DollMods)
{
    /// <param name="mo2Ini">ModOrganizer.ini to use; by default, the global instance that holds Additional Hearthfire Dolls.</param>
    /// <param name="dollMod">Plugin to use instead of those of MO2.</param>
    public static ModEnvironment Resolve(string? mo2Ini, string? dollMod)
    {
        var inis = mo2Ini is not null
            ? [mo2Ini]
            : Mo2Instance.FindGlobalInstanceInis(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
        foreach (var instance in inis.Select(Mo2Instance.Load))
        {
            var plugins = dollMod is not null ? [Path.GetFullPath(dollMod)] : ProvidersIn(instance.ModsDirectory);
            if (plugins.Count > 0)
            {
                return new ModEnvironment(instance, GameInstallation.Load(instance.GamePath), plugins);
            }
        }

        throw new ModException($"{Dolls.DollMod.PluginFileName} introuvable dans les instances MO2 : installer Additional Hearthfire Dolls, ou passer --mo2-ini ou --doll-mod.");
    }

    private static List<string> ProvidersIn(string modsDirectory) =>
        Directory.Exists(modsDirectory)
            ? [.. Directory.EnumerateDirectories(modsDirectory)
                .Select(mod => Path.Combine(mod, Dolls.DollMod.PluginFileName))
                .Where(File.Exists)
                .Order(StringComparer.OrdinalIgnoreCase)]
            : [];
}
