using AoC.Shared;
using System.Text.RegularExpressions;

namespace AoC2026.Day05;

public class PartOne(string input) : Solution(input)
{
    public override long Solve()
    {
        var buttons = File.ReadAllLines(Input)[0]
                          .Split(' ')
                          .Select(Button.CreateButton)
                          .ToArray();

        var displayResult = new List<int>();

        foreach (var btn1 in buttons)
        {
            displayResult.Add(StartClicking([btn1]));

            foreach (var btn2 in buttons)
            {
                displayResult.Add(StartClicking([btn1, btn2]));

                foreach (var btn3 in buttons)
                {
                    displayResult.Add(StartClicking([btn1, btn2, btn3]));
                }
            }
        }
        return displayResult.Distinct().Sum();
    }

    private static int StartClicking(Button[] buttons)
    {
        var display = "0";

        foreach (var btn in buttons)
        {
            display = btn.Press(display);
        }

        return int.Parse(display);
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
            => display.Length == 4 ? display : display + buttonValue;
    };

    // [*A]
    private class ButtonMultiply(string value) : Button
    {
        private readonly int buttonValue = int.Parse(value[2..^1]);

        public override string Press(string display)
            => (int.Parse(display) * buttonValue).ToString();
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
            => Convert.ToString(int.Parse(display), 8);
    };

    // [bksp]
    private class ButtonBackspace(string _) : Button
    {
        public override string Press(string display)
            => display.Length == 1 ? "0" : display[..^1];
    };
}