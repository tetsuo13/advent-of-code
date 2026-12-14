using System.Text;
using AdventOfCode.Common;

namespace AdventOfCode.Calendar.Year2026.Day04;

[PuzzleInfo(2026, 4, "Perilous Pier")]
public class Solution : BaseSolution
{
    private const string IllegibleColor = "?";

    public override object Run(RunMode runMode)
    {
        var barcodes = ReadInput();

        return runMode switch
        {
            RunMode.PartOne => TotalInstructions(barcodes, false),
            RunMode.PartTwo => TotalInstructions(barcodes, true),
            _ => throw new ArgumentOutOfRangeException(nameof(runMode))
        };
    }

    private static int TotalInstructions(string[] barcodes, bool removeNewlines)
    {
        var totalInstructions = 0;

        if (removeNewlines)
        {
            barcodes = [string.Join(string.Empty, barcodes)];
        }

        foreach (var barcode in barcodes)
        {
            for (var numInstructions = 1; numInstructions <= barcode.Length; numInstructions++)
            {
                if (CanReproduceWithInstructions(barcode, numInstructions))
                {
                    totalInstructions += numInstructions;
                    break;
                }
            }
        }

        return totalInstructions;

        static bool CanReproduceWithInstructions(string code, int numInstructions)
        {
            var groups = new Dictionary<int, StringBuilder>();

            for (var i = 0; i < code.Length; i++)
            {
                var result = i % numInstructions;

                if (!groups.TryGetValue(result, out StringBuilder? value))
                {
                    value = new StringBuilder();
                    groups[result] = value;
                }

                value.Append(code[i]);
            }

            // Are any of the groups greater than 1 character in length?
            return groups

                // Remove all illegible colors since they can be replaced with
                // any legible colors anyway. They don't alter the total
                // instruction count.
                .Select(x => x.Value.Replace(IllegibleColor, string.Empty))

                // Break group down to core unique colors.
                .Select(x => string.Join(string.Empty, x.ToString().Distinct()))
                .Distinct()

                // Group should require just one color to print it.
                // Including zero because the group may just be illegibles.
                .All(x => x.Length < 2);
        }
    }
}
