namespace AdventOfCode2026;

public class Day01 : BaseDay
{
    private readonly string _input;

    public Day01()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public Day01(string input)
    {
        _input = input;
    }

    public override ValueTask<string> Solve_1()
    {
        var ids = new List<int>();

        using var stringReader = new StringReader(_input);
        while (stringReader.ReadLine() is { } line)
        {
            ids.Add(int.Parse(line));
        }

        var sortedGrouped = ids.CountBy(x => x)
            .OrderByDescending(x => x.Value);

        var result = 1;
        foreach (var group in sortedGrouped.Take(3))
        {
            result *= group.Key;
        }
        return new ValueTask<string>(result.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var ids = new List<int>();

        using var stringReader = new StringReader(_input);
        while (stringReader.ReadLine() is { } line)
        {
            ids.Add(int.Parse(line));
        }

        var sortedGrouped = ids.CountBy(x => x)
            .OrderBy(x => x.Value);

        var result = 1;
        foreach (var group in sortedGrouped.Take(3))
        {
            result *= group.Key;
        }
        return new ValueTask<string>(result.ToString());
    }
}
