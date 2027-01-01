namespace GameAssets;

internal sealed record Options(string Game, string Out, string? DollMod, IReadOnlyList<string> Patterns)
{
    public string Data => Path.Combine(Game, "Data");

    public static Options Parse(IEnumerable<string> args)
    {
        string? game = null, output = null, dollMod = null;
        var patterns = new List<string>();
        using var it = args.GetEnumerator();
        while (it.MoveNext())
        {
            switch (it.Current)
            {
                case "--game":
                    game = Next(it, "--game");
                    break;
                case "--out":
                    output = Next(it, "--out");
                    break;
                case "--doll-mod":
                    dollMod = Next(it, "--doll-mod");
                    break;
                default:
                    patterns.Add(it.Current);
                    break;
            }
        }
        return new Options(
            game ?? throw new UsageException("--game DIR is missing"),
            output ?? throw new UsageException("--out DIR is missing"),
            dollMod,
            patterns);
    }

    private static string Next(IEnumerator<string> it, string name) =>
        it.MoveNext() ? it.Current : throw new UsageException($"{name} needs a value");
}

internal sealed class UsageException(string message) : Exception(message);
