namespace HearthfireDollsQuestMarkers.Papyrus;

/// <summary>A Papyrus script shipped with the mod, compiled from <c>src/Papyrus</c>.</summary>
/// <param name="Parent">Script it extends.</param>
internal sealed record ShippedScript(string Name, string Parent)
{
    public string SourceFileName => Name + ".psc";

    public string CompiledFileName => Name + ".pex";

    public override string ToString() => Name;
}

/// <summary>The scripts of the mod and the names their properties are bound by, shared by the generator and the verifier.</summary>
internal static class ModScripts
{
    /// <summary>State of the collection, of the doll quests and of their markers (tracker quest).</summary>
    public static readonly ShippedScript Tracker = new("HFDQM_Tracker", "Quest");

    /// <summary>Reports the dolls picked up and the save loads (player alias of the tracker quest).</summary>
    public static readonly ShippedScript PlayerAlias = new("HFDQM_PlayerAlias", "ReferenceAlias");

    /// <summary>Reports the player coming near a marker (target aliases of the doll quests).</summary>
    public static readonly ShippedScript MarkerAlias = new("HFDQM_MarkerAlias", "ReferenceAlias");

    /// <summary>SkyUI configuration menu (menu quest).</summary>
    public static readonly ShippedScript Config = new("HFDQM_Config", "SKI_ConfigBase");

    public static readonly IReadOnlyList<ShippedScript> All = [Tracker, PlayerAlias, MarkerAlias, Config];

    /// <summary>SkyUI's player alias script: registers the menu again on each save load.</summary>
    public const string SkyUiPlayerLoadGameAlias = "SKI_PlayerLoadGameAlias";

    /// <summary>Function of <see cref="Tracker"/> returning the version as a literal: a save would keep an old property value.</summary>
    public const string VersionFunction = "Version";

    /// <summary>Property holding the tracker script, in <see cref="Config"/> and <see cref="MarkerAlias"/>.</summary>
    public const string TrackerProperty = "Tracker";

    /// <summary>Property holding the list of the dolls, in <see cref="Tracker"/> and <see cref="PlayerAlias"/>.</summary>
    public const string DollListProperty = "DollList";

    /// <summary>
    /// Other properties of <see cref="Tracker"/>. The last three are parallel to <see cref="DollListProperty"/>, in the
    /// order of the doll table.
    /// </summary>
    public static class TrackerProperties
    {
        public const string WelcomeMessage = "WelcomeMessage";
        public const string ThemeQuests = "ThemeQuests";
        public const string FirstDolls = "FirstDolls";
        public const string DollRefs = "DollRefs";
        public const string Anchors = "Anchors";
        public const string Places = "Places";
    }
}
