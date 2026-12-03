using AdventOfCode.Calendar.Year2026.Day02;
using AdventOfCode.Common;
using Xunit;

namespace AdventOfCode.Tests.Calendar.Year2026;

public class Day02Tests
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void PartOne(string program, int expectedDistance)
    {
        var solution = new SolutionTestWrapper<Solution>([program]);
        Assert.Equal(expectedDistance, solution.Run(RunMode.PartOne));
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void PartTwo(string program, int expectedDistance)
    {
        var solution = new SolutionTestWrapper<Solution>([program]);
        Assert.Equal(expectedDistance, solution.Run(RunMode.PartTwo));
    }
}
