using AoC.Shared;
using System.Text.RegularExpressions;

namespace AoC2026.Day05;

public class PartTwo(string input, int maxButtonSequence) : Solution(input)
{
    public override long Solve()
    {
        var buttons = File.ReadAllLines(Input)[0]
                          .Split(' ')
                          .Select(Button.CreateButton)
                          .ToArray();

        var displayResult = new List<string>();

        var displays = new HashSet<string>() { "0" };

        for (var i = 0; i < maxButtonSequence; i++)
        {
            var tmpDisplays = displays.ToArray();

            foreach (var btn in buttons)
            {
                foreach (var tmpDisplay in tmpDisplays)
                {
                    displays.Add(btn.Press(tmpDisplay));
                }
            }
        }

        return displays.Sum(long.Parse);
    }

    private abstract class Button
    {
        public abstract string Press(string display);

        public static Button CreateButton(string v)
        {
            if (Regex.IsMatch(v, "\\[\\d\\]"))
            {
                return new ButtonAppend(v);
            }
            else if (Regex.IsMatch(v, "\\[\\*\\d\\]"))
            {
                return new ButtonMultiply(v);
            }
            else if (Regex.IsMatch(v, "\\[\\/\\d\\]"))
            {
                return new ButtonDivide(v);
            }
            else if (Regex.IsMatch(v, "\\[\\d->\\d\\]"))
            {
                return new ButtonReplace(v);
            }
            else if (v == "[oct]")
            {
                return new ButtonOctal(v);
            }
            else if (v == "[bksp]")
            {
                return new ButtonBackspace(v);
            }

            throw new NotImplementedException();
        }
    };

    // [A]
    private class ButtonAppend(string value) : Button
    {
        private readonly string buttonValue = value[1..^1];

        public override string Press(string display)
        {
            if (display == "0")
            {
                return buttonValue;
            }
            if (display.Length == 4)
            {
                return display;
            }

            return display + buttonValue;
        }
    };

    // [*A]
    private class ButtonMultiply(string value) : Button
    {
        private readonly int buttonValue = int.Parse(value[2..^1]);

        public override string Press(string display)
        {
            var v = (int.Parse(display) * buttonValue).ToString();
            return v.Length > 4 ? display : v;
        }
    };

    // [/A]
    private class ButtonDivide(string value) : Button
    {
        private readonly int buttonValue = int.Parse(value[2..^1]);

        public override string Press(string display)
            => display == "0" ? "0" : ((int)Math.Floor(double.Parse(display) / buttonValue)).ToString();
    };

    // [A->B]
    private class ButtonReplace(string value) : Button
    {
        private readonly string firstValue = value[1..^1].Split("->")[0];
        private readonly string secondValue = value[1..^1].Split("->")[1];

        public override string Press(string display)
            => display == "0" ? secondValue : display.Replace(firstValue, secondValue);
    };

    // [oct]
    private class ButtonOctal(string _) : Button
    {
        public override string Press(string display)
        {
            var v = Convert.ToString(int.Parse(display), 8);
            return v.Length > 4 ? display : v;
        }
    };

    // [bksp]
    private class ButtonBackspace(string _) : Button
    {
        public override string Press(string display)
            => display.Length == 1 ? "0" : display[..^1];
    };
}