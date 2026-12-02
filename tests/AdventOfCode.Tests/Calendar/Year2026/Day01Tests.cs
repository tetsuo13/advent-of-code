using AdventOfCode.Calendar.Year2026.Day01;
using AdventOfCode.Common;
using Xunit;

namespace AdventOfCode.Tests.Calendar.Year2026;

public class Day01Tests
{
    private readonly string[] _input =
    [
        "57",
        "57",
        "55",
        "57",
        "76",
        "78",
        "57",
        "45",
        "43",
        "78",
        "43",
        "76",
        "43",
        "78",
        "57",
        "45",
        "57",
        "76",
        "43",
        "43",
        "76"
    ];

    [Theory]
    [InlineData(RunMode.PartOne, 186276)]
    [InlineData(RunMode.PartTwo, 193050)]
    public void Example(RunMode runMode, int expected)
    {
        var solution = new SolutionTestWrapper<Solution>(_input);
        Assert.Equal(expected, solution.Run(runMode));
    }
}
