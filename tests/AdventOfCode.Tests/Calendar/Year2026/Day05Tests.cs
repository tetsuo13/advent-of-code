using AdventOfCode.Calendar.Year2026.Day05;
using AdventOfCode.Common;
using Xunit;

namespace AdventOfCode.Tests.Calendar.Year2026;

public class Day05Tests
{
    private readonly string[] _input =
    [
        "[9] [*9] [/2] [1->9] [oct] [bksp]"
    ];

    [Theory]
    [InlineData(RunMode.PartOne, 4268)]
    // [InlineData(RunMode.PartTwo, 35332647)]
    public void Example(RunMode runMode, int expected)
    {
        var solution = new SolutionTestWrapper<Solution>(_input);
        Assert.Equal(expected, solution.Run(runMode));
    }
}
