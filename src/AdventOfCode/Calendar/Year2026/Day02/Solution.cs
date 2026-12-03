using System.Text;
using AdventOfCode.Common;

namespace AdventOfCode.Calendar.Year2026.Day02;

[PuzzleInfo(2026, 2, "Fulminating Farmland")]
public class Solution : BaseSolution
{
    private const string Waypoints = "roygbv";

    public override object Run(RunMode runMode)
    {
        var program = ReadInput()[0];

        return runMode switch
        {
            RunMode.PartOne => TotalProgramDistance(program),
            RunMode.PartTwo => TotalProgramDistance(RearrangeForDistanceMaxing(program)),
            _ => throw new ArgumentOutOfRangeException(nameof(runMode))
        };
    }

    /// <summary>
    /// Short circuits having to brute-force by recognizing a pattern.
    /// Rearrange the instructions in <paramref name="program"/> such that
    /// all 'r' instructions are first since they carry the maximum distance
    /// of 6, then all 'v' since they're furthest from 'r' at 5, followed by
    /// 'b' at 4, 'g' at 3, and so on backwards.
    /// </summary>
    private static string RearrangeForDistanceMaxing(string program)
    {
        var rearranged = new StringBuilder(program.Length);

        rearranged.Append(Waypoints[0], program.Count(x => x == Waypoints[0]));

        for (var i = Waypoints.Length - 1; i > 0; i--)
        {
            rearranged.Append(Waypoints[i], program.Count(x => x == Waypoints[i]));
        }

        return rearranged.ToString();
    }

    /// <summary>
    /// Brute-force algorithm. Will loop around the base set of unique
    /// waypoints, <see cref="Waypoints"/>.
    /// </summary>
    private static int TotalProgramDistance(string program)
    {
        var curPos = 0;
        var totalDistance = 0;

        foreach (var instruction in program)
        {
            var distance = 0;

            do
            {
                // Look to the next waypoint for the instruction, never the
                // current one. If the current waypoint is "r" and the
                // instruction is "r" then it must loop back around instead.
                if (distance > 0 && Waypoints[curPos] == instruction)
                {
                    break;
                }

                curPos++;
                distance++;

                if (curPos >= Waypoints.Length)
                {
                    curPos = 0;
                }
            } while (true);

            totalDistance += distance;
        }

        return totalDistance;
    }
}
