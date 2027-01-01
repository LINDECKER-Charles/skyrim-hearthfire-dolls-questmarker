using System.Text.Json;
using HearthfireDollsQuestMarkers.Dolls;

namespace HearthfireDollsQuestMarkers.Texts;

/// <summary>Journal texts of one doll quest.</summary>
internal sealed record ThemeTexts(string Title, string Started, string Completed);

/// <summary>Objective patterns, by <see cref="PlaceKind"/>, with the <c>{doll}</c> and <c>{place}</c> slots.</summary>
internal sealed record ObjectiveTexts(string In, string Near)
{
    public const string DollSlot = "{doll}";
    public const string PlaceSlot = "{place}";

    public string For(PlaceKind kind, string doll, string place) =>
        (kind == PlaceKind.In ? In : Near)
            .Replace(DollSlot, doll, StringComparison.Ordinal)
            .Replace(PlaceSlot, place, StringComparison.Ordinal);
}

/// <summary>Every text the mod adds, in one language: <c>data/texts/&lt;language&gt;.json</c>.</summary>
/// <param name="Dolls">Name of each doll in its objective, by key of the doll table.</param>
/// <param name="Menu">MCM texts by key, without the <see cref="MenuTranslations.KeyPrefix"/>.</param>
internal sealed record ModTexts(
    ObjectiveTexts Objectives,
    string Welcome,
    IReadOnlyDictionary<string, string> Dolls,
    IReadOnlyDictionary<string, ThemeTexts> Themes,
    IReadOnlyDictionary<string, string> Menu)
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    /// <summary>Texts of every file named by <see cref="GameLanguage.All"/>, by file name.</summary>
    public static IReadOnlyDictionary<string, ModTexts> LoadAll(string directory, DollTable table)
    {
        var all = GameLanguage.All.Select(l => l.TextsName).Distinct().ToDictionary(name => name, name => Load(Path.Combine(directory, name + ".json")));
        var problems = all.SelectMany(t => t.Value.Problems(table, all[GameLanguage.English]).Select(p => $"{t.Key} : {p}")).ToList();
        return problems.Count == 0 ? all : throw ModException.WithDetails("Textes invalides :", problems);
    }

    public IEnumerable<string> Problems(DollTable table, ModTexts reference)
    {
        foreach (var pattern in new[] { Objectives.In, Objectives.Near })
        {
            foreach (var slot in new[] { ObjectiveTexts.DollSlot, ObjectiveTexts.PlaceSlot })
            {
                if (pattern.Split(slot).Length != 2)
                {
                    yield return $"objectif « {pattern} » : {slot} attendu une fois";
                }
            }
        }

        var problems = KeyProblems("thème", table.Themes, Themes.Keys)
            .Concat(KeyProblems("poupée", table.Dolls.Select(d => d.Key), Dolls.Keys))
            .Concat(KeyProblems("texte de menu", reference.Menu.Keys, Menu.Keys));
        foreach (var problem in problems)
        {
            yield return problem;
        }

        // A tab or a line break would end the entry in the menu file; '<' opens a text tag in the journal.
        var texts = Menu.Values.Append(Welcome).Concat(Dolls.Values).Concat(Themes.Values.SelectMany(t => new[] { t.Title, t.Started, t.Completed }));
        foreach (var text in texts.Where(t => string.IsNullOrWhiteSpace(t) || t.AsSpan().IndexOfAny("\t\r\n<>") >= 0))
        {
            yield return $"texte vide ou avec un caractère réservé : « {text} »";
        }
    }

    private static IEnumerable<string> KeyProblems(string what, IEnumerable<string> expected, IEnumerable<string> actual) =>
        expected.Except(actual).Select(key => $"{what} {key} absent").Concat(actual.Except(expected).Select(key => $"{what} {key} inconnu"));

    private static ModTexts Load(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<ModTexts>(File.ReadAllText(path), Json) ?? throw new ModException($"{path} vide.");
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            throw new ModException($"{path} illisible : {ex.Message}", ex);
        }
    }
}
