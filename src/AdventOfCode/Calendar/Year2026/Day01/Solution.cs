using AdventOfCode.Common;

namespace AdventOfCode.Calendar.Year2026.Day01;

[PuzzleInfo(2026, 1, "Dusty Shed")]
public class Solution : BaseSolution
{
    public override object Run(RunMode runMode)
    {
        var idList = ReadInput();

        return runMode switch
        {
            RunMode.PartOne => MultiplyCommonIds(idList, true),
            RunMode.PartTwo => MultiplyCommonIds(idList, false),
            _ => throw new ArgumentOutOfRangeException(nameof(runMode))
        };
    }

    private static int MultiplyCommonIds(string[] idList, bool mostCommon)
    {
        var listGroup = idList.Select(int.Parse)
            .GroupBy(x => x)
            .Select(x => new { Id = x.Key, Sum = x.Count() });

        var ordered = mostCommon ? listGroup.OrderByDescending(g => g.Sum) : listGroup.OrderBy(g => g.Sum);

        return ordered.Take(3).Aggregate(1, (a, b) => a * b.Id);
    }
}
