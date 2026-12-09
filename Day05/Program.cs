using System.Globalization;

namespace Day05;

internal static class Program
{
    internal static void Main()
    {
        Part1();
        Part2();
    }

    private static void Part1()
    {
        var buttons = File.ReadLines("input.txt").First()
            .Split()
            .Select(Button.Parse)
            .ToList();

        var numbers = new HashSet<long>();
        PressCombinations(buttons, 3, 0, numbers);
        Console.WriteLine($"Part 1: {numbers.Sum()}");
    }

    private static void Part2()
    {
        var buttons = File.ReadLines("input.txt").First()
            .Split()
            .Select(Button.Parse)
            .ToList();

        var numbers = new HashSet<long>();
        FindAllReachableNumbers(buttons, 0, numbers);
        Console.WriteLine($"Part 2: {numbers.Sum()}");
    }

    private static void PressCombinations(List<Button> buttons, int pressesLeft, long value, HashSet<long> foundNumbers)
    {
        foreach (var button in buttons)
        {
            var newValue = button.Apply(value);
            if (pressesLeft > 1)
            {
                PressCombinations(buttons, pressesLeft - 1, newValue, foundNumbers);
            }
            else
            {
                foundNumbers.Add(newValue);
            }
        }
    }

    private static void FindAllReachableNumbers(List<Button> buttons, long value, HashSet<long> foundNumbers)
    {
        foreach (var button in buttons)
        {
            var newValue = button.Apply(value);
            if (newValue < 10_000 && foundNumbers.Add(newValue))
            {
                FindAllReachableNumbers(buttons, newValue, foundNumbers);
            }
        }
    }

    private abstract record Button
    {
        public static Button Parse(string spec)
        {
            // Forms: [9] [*9] [/2] [1->9] [oct] [bksp]
            var content = spec.AsSpan()[1..^1];
            if (DigitButton.TryParse(content) is { } digitButton) return digitButton;
            if (MultiplyButton.TryParse(content) is { } multiplyButton) return multiplyButton;
            if (DivideButton.TryParse(content) is { } divideButton) return divideButton;
            if (ReplaceButton.TryParse(content) is { } replaceButton) return replaceButton;
            if (OctalButton.TryParse(content) is { } octalButton) return octalButton;
            if (BackspaceButton.TryParse(content) is { } backspaceButton) return backspaceButton;
            throw new Exception($"Failed to parse: {spec}");
        }

        public abstract long Apply(long value);
    }

    private record DigitButton(int Value) : Button
    {
        public static DigitButton? TryParse(ReadOnlySpan<char> content)
        {
            if (int.TryParse(content, out var val))
            {
                return new DigitButton(val);
            }

            return null;
        }

        public override long Apply(long value)
        {
            if (value == 0)
            {
                return Value;
            }
            else
            {
                return value * 10 + Value;
            }
        }
    }

    private record MultiplyButton(int Value) : Button
    {
        public static MultiplyButton? TryParse(ReadOnlySpan<char> content)
        {
            if (content[0] == '*' && int.TryParse(content[1..], out var val))
            {
                return new MultiplyButton(val);
            }

            return null;
        }

        public override long Apply(long value)
        {
            return value * Value;
        }
    }

    private record DivideButton(int Value) : Button
    {
        public static DivideButton? TryParse(ReadOnlySpan<char> content)
        {
            if (content[0] == '/' && int.TryParse(content[1..], out var val))
            {
                return new DivideButton(val);
            }

            return null;
        }

        public override long Apply(long value)
        {
            return value / Value;
        }
    }

    private record ReplaceButton(char From, char To) : Button
    {
        public static ReplaceButton? TryParse(ReadOnlySpan<char> content)
        {
            if (content.Contains('-'))
            {
                var from = content[0];
                var to = content[3];
                return new ReplaceButton(from, to);
            }

            return null;
        }

        public override long Apply(long value)
        {
            var asString = value.ToString(CultureInfo.InvariantCulture);
            var replaced = asString.Replace(From, To);
            return int.Parse(replaced);
        }
    }

    private record OctalButton() : Button
    {
        public static OctalButton? TryParse(ReadOnlySpan<char> content)
        {
            if (content is "oct")
            {
                return new OctalButton();
            }

            return null;
        }

        public override long Apply(long value)
        {
            var octal = Convert.ToString(value, 8);
            return int.Parse(octal);
        }
    }

    private record BackspaceButton() : Button
    {
        public static BackspaceButton? TryParse(ReadOnlySpan<char> content)
        {
            if (content is "bksp")
            {
                return new BackspaceButton();
            }

            return null;
        }

        public override long Apply(long value)
        {
            return value / 10;
        }
    }
}