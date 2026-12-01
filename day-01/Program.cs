using System.Globalization;
using System.Numerics;

var leastCommon = args.Length > 0 && args[0] == "--part2";
var pathIndex = leastCommon ? 1 : 0;

if (args.Length > pathIndex + 1)
{
    Console.Error.WriteLine("Usage: dotnet run -- [--part2] [input-file]");
    return 1;
}

var path = args.Length == pathIndex ? "input.txt" : args[pathIndex];

try
{
    Span<KeyValuePair<int, int>> ranked = stackalloc KeyValuePair<int, int>[4];
    var rankedCount = 0;

    foreach (var entry in ReadIds(path).CountBy(id => id))
    {
        var position = 0;
        while (position < rankedCount &&
            (leastCommon ? ranked[position].Value <= entry.Value : ranked[position].Value >= entry.Value))
        {
            position++;
        }

        if (position == ranked.Length)
        {
            continue;
        }

        rankedCount = Math.Min(rankedCount + 1, ranked.Length);
        for (var index = rankedCount - 1; index > position; index--)
        {
            ranked[index] = ranked[index - 1];
        }

        ranked[position] = entry;
    }

    if (rankedCount < 3)
    {
        Console.Error.WriteLine("Input must contain at least three distinct IDs.");
        return 1;
    }

    if (rankedCount == ranked.Length && ranked[2].Value == ranked[3].Value)
    {
        Console.Error.WriteLine("Cannot choose three IDs: third and fourth place have the same count.");
        return 1;
    }

    var product = (BigInteger)ranked[0].Key * ranked[1].Key * ranked[2].Key;
    Console.WriteLine(product.ToString(CultureInfo.InvariantCulture));
    return 0;
}
catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
    or ArgumentException or FormatException)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}

static IEnumerable<int> ReadIds(string path)
{
    var lineNumber = 0;

    foreach (var line in File.ReadLines(path))
    {
        lineNumber++;
        if (!int.TryParse(line, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
        {
            throw new FormatException($"{path}:{lineNumber}: expected a 32-bit integer ID.");
        }

        yield return id;
    }
}
