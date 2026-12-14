using AdventOfCode.Calendar.Year2026.Day04;
using AdventOfCode.Common;
using Xunit;

namespace AdventOfCode.Tests.Calendar.Year2026;

public class Day04Tests
{
    [Fact]
    public void Example()
    {
        string[] input =
        [
            "rgbrgbrgbr",
            "?rv",
            "o??v???y",
            "??bg?v??",
            "??b?????",
            "???"
        ];
        var solution = new SolutionTestWrapper<Solution>(input);
        Assert.Equal(16, solution.Run(RunMode.PartOne));
    }

    [Fact]
    public void PartTwo()
    {
        string[] input =
        [
            "rro??",
            "?g",
            "?g???",
            "??r?????",
            "??g?",
            "??",
            "yy?v?o",
            "???v",
            "b?g??",
            "?y??v?or",
            "????r?o",
            "??",
            "?????",
            "?r??v?r"
        ];
        var solution = new SolutionTestWrapper<Solution>(input);
        Assert.Equal(16, solution.Run(RunMode.PartTwo));
    }
}
