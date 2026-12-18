using System.Globalization;
using AdventOfCode.Common;

namespace AdventOfCode.Calendar.Year2026.Day05;

[PuzzleInfo(2026, 5, "Rhythmic Factory")]
public class Solution : BaseSolution
{
    private readonly Dictionary<Tuple<int, string>, int> _buttonMemory = new();

    public override object Run(RunMode runMode)
    {
        var buttons = ReadInput()[0].Split(' ');

        return runMode switch
        {
            RunMode.PartOne => SumReachableNumbers(buttons, 3),
            RunMode.PartTwo => 0,
            _ => throw new ArgumentOutOfRangeException(nameof(runMode))
        };
    }

    private int PressButton(int displayedValue, string button)
    {
        var key = Tuple.Create(displayedValue, button);

        if (_buttonMemory.TryGetValue(key, out int previousValue))
        {
            return previousValue;
        }

        var originalDisplayedValue = displayedValue;

        if (button.Length == 3) // [A]
        {
            displayedValue = int.Parse(displayedValue.ToString(CultureInfo.InvariantCulture) + button[1]);
        }
        else if (button[1] == '*') // [*A]
        {
            displayedValue *= int.Parse(button.Substring(2, 1));
        }
        else if (button[1] == '/') // [/A]
        {
            displayedValue /= int.Parse(button.Substring(2, 1));
        }
        else if (button[2] == '-') // [A->B]
        {
            var needle = button[1];
            var replacement = button[4];
            displayedValue = int.Parse(displayedValue.ToString(CultureInfo.InvariantCulture)
                .Replace(needle, replacement));
        }
        else if (button == "[oct]")
        {
            displayedValue = int.Parse(Convert.ToString(displayedValue, 8));
        }
        else if (button == "[bksp]")
        {
            if (displayedValue < 10)
            {
                displayedValue = 0;
            }
            else
            {
                displayedValue /= 10;
            }
        }
        else
        {
            throw new NotSupportedException($"Unknown button: {button}");
        }

        if (displayedValue > 9999)
        {
            _buttonMemory.Add(key, originalDisplayedValue);
            return originalDisplayedValue;
        }

        _buttonMemory.Add(key, displayedValue);
        return displayedValue;
    }

    private readonly HashSet<int> _uniqueNumbers = [];

    private void RecursiveSumReachableNumbers(int totalButtonPresses, string[] buttons, int sum)
    {
        if (totalButtonPresses < 1)
        {
            _uniqueNumbers.Add(sum);
            return;
        }

        foreach (var b in buttons)
        {
            RecursiveSumReachableNumbers(totalButtonPresses - 1, buttons, PressButton(sum, b));
        }
    }

    private int SumReachableNumbers(string[] buttons, int levels)
    {
        RecursiveSumReachableNumbers(levels, buttons, 0);
        return _uniqueNumbers.Sum();

        var sum = 0;
        var uniqueNumbers = new HashSet<int>();

        foreach (var t2 in buttons)
        {
            int displayedValue = 0;

            displayedValue = PressButton(displayedValue, t2);

            if (uniqueNumbers.Add(displayedValue))
            {
                sum += displayedValue;
            }

            foreach (var t1 in buttons)
            {
                int temp = PressButton(displayedValue, t1);

                if (uniqueNumbers.Add(temp))
                {
                    sum += temp;
                }

                foreach (var t in buttons)
                {
                    int temp2 = PressButton(temp, t);

                    if (uniqueNumbers.Add(temp2))
                    {
                        sum += temp2;
                    }
                }
            }
        }

        return sum;
    }
}
