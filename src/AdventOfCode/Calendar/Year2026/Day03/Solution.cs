using AdventOfCode.Common;

namespace AdventOfCode.Calendar.Year2026.Day03;

[PuzzleInfo(2026, 3, "Foggy Forest")]
public class Solution : BaseSolution
{
    private const char Tree = '#';

    public override object Run(RunMode runMode)
    {
        var map = ReadInput();

        if (map[0].Length != map.Length)
        {
            throw new IndexOutOfRangeException("Map is not a perfect square");
        }

        return runMode switch
        {
            RunMode.PartOne => SquaresInMap(map, false),
            RunMode.PartTwo => SquaresInMap(map, true),
            _ => throw new ArgumentOutOfRangeException(nameof(runMode))
        };
    }

    private static int SquaresInMap(string[] map, bool withRotation)
    {
        var squares = 0;

        for (var x = 0; x < map[0].Length; x++)
        {
            for (var y = 0; y < map.Length; y++)
            {
                // Found top-left point of square, fan out to find the other
                // 3 points of the square.
                if (map[x][y] == Tree)
                {
                    // The starting point, the top-left corner, may overlap
                    // multiple squares.
                    squares += withRotation ? SquaresFromPointWithRotation(map, x, y) : SquaresFromPoint(map, x, y);
                }
            }
        }

        return squares;
    }

    /// <summary>
    /// Using the top-left corner of the square, will find the slope to the
    /// next corner and then rotate the slope around to look for where the
    /// other two corners would be.
    /// </summary>
    private static int SquaresFromPointWithRotation(string[] map, int x, int y)
    {
        var squares = 0;

        for (var xx = x; xx < map.Length; xx++)
        {
            for (var yy = y + 1; yy < map.Length; yy++)
            {
                if (map[xx][yy] != Tree)
                {
                    continue;
                }

                // Found either top-right or bottom-left.
                var rise = xx - x;
                var run = yy - y;

                // Found bottom-left
                if (run < 0)
                {
                    if (map[xx + rise][yy + run] == Tree && // Bottom-right
                        map[x + rise][y + rise] == Tree) // Top-right
                    {
                        squares++;
                    }
                }
                else // Found top-right
                {
                    if (x + run >= 0 && x + run < map.Length &&
                        xx + run >= 0 && xx + run < map.Length &&
                        y - rise >= 0 && y - rise < map.Length &&
                        yy - rise >= 0 && yy - rise < map.Length &&
                        map[x + run][y - rise] == Tree && // Bottom-left
                        map[xx + run][yy - rise] == Tree) // Bottom-right
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }

    private static int SquaresFromPoint(string[] map, int x, int y)
    {
        var squares = 0;

        // Fan out horizontally
        for (var xx = x + 1; xx < map[0].Length; xx++)
        {
            if (map[xx][y] != Tree)
            {
                continue;
            }

            // Found the top-right corner.

            // The distance between x-coordinates should be the same
            // as the distance between y-coordinates in order to make a
            // square.
            var length = xx - x;

            // Fan out vertically
            for (var yy = y + 1; yy < map.Length; yy++)
            {
                if (map[x][yy] == Tree &&  // Bottom-left corner
                    map[xx][yy] == Tree && // Bottom-right corner
                    yy - y == length)      // Height equals length
                {
                    squares++;
                }
            }
        }

        return squares;
    }
}
