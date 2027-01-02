using Mutagen.Bethesda.Plugins;

namespace HearthfireDollsQuestMarkers;

/// <summary>Identity of the mod, shared by the plugin, the scripts check, the archive and the MO2 folder.</summary>
internal static class ModInfo
{
    public const string Name = "Hearthfire Dolls Quest Markers";
    public const string Version = "0.2.0";
    public const string FilePrefix = "HearthfireDollsQuestMarkers";
    public const string PluginFileName = FilePrefix + ".esp";
    public const string Author = "HexAnti";
    public const string Repository = "https://github.com/LINDECKER-Charles/skyrim-hearthfire-dolls-questmarker";

    /// <summary>Additional Hearthfire Dolls by Kelretu, Nexus 46930: required master, never edited.</summary>
    public const string DollModUrl = "https://www.nexusmods.com/skyrimspecialedition/mods/46930";

    /// <summary>Start of the plugin description: ties a built plugin to the version it was built for.</summary>
    public const string VersionStamp = Name + " " + Version + ":";

    public static readonly ModKey PluginKey = ModKey.FromFileName(PluginFileName);
}
