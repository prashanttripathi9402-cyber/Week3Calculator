using System.Globalization;

namespace Calculator;

public sealed class Engine
{
    private const int MaxDigits = 16;
    private static readonly CultureInfo Format = CultureInfo.InvariantCulture;
    private decimal accumulator;
    private string pending = "";
    private bool startEntry = true;
    private bool hasError;

    public string Display { get; private set; } = "0";
    public string History => hasError ? "Press C or enter a number" :
        pending == "" ? "" : $"{accumulator.ToString(Format)} {pending}";

    public void Press(string key)
    {
        if (key == "C") Reset();
        else if (key == "." || (key.Length == 1 && char.IsAsciiDigit(key[0])))
            EnterNumber(key);
        else if (!hasError)
        {
            switch (key)
            {
                case "CE": Display = "0"; startEntry = false; break;
                case "⌫": Backspace(); break;
                case "±": ToggleSign(); break;
                case "+" or "−" or "×" or "÷" or "=": ApplyOperator(key); break;
            }
        }
    }

    private void Reset(string? message = null)
    {
        accumulator = 0;
        pending = "";
        startEntry = true;
        hasError = message != null;
        Display = message ?? "0";
    }

    private void EnterNumber(string key)
    {
        if (hasError) Reset();
        if (startEntry) Display = "0";
        startEntry = false;

        // Keep the decimal point visible while the fractional part is unfinished.
        if (key == ".")
        {
            if (!Display.Contains('.')) Display += ".";
            return;
        }

        if (Display.Count(char.IsAsciiDigit) >= MaxDigits) return;
        Display = Display switch
        {
            "0" => key,
            "-0" => "-" + key,
            _ => Display + key
        };
    }

    private void Backspace()
    {
        if (startEntry) return;
        Display = Display.TrimStart('-').Length <= 1 ? "0" : Display[..^1];
    }

    private void ToggleSign()
    {
        if (startEntry && pending != "") Display = "0";
        Display = Display.StartsWith('-') ? Display[1..] : "-" + Display;
        startEntry = false;
    }

    private void ApplyOperator(string key)
    {
        // An operator correction must not reuse the displayed left operand.
        if (startEntry && pending != "")
        {
            if (key != "=") pending = key;
            return;
        }

        try
        {
            decimal right = decimal.Parse(Display, Format);
            accumulator = Evaluate(accumulator, pending, right);
            Display = accumulator.ToString("0.############################", Format);
            pending = key == "=" ? "" : key;
            startEntry = true;
        }
        catch (DivideByZeroException) { Reset("Cannot divide by zero"); }
        catch (OverflowException) { Reset("Number too large"); }
    }

    private static decimal Evaluate(decimal left, string operation, decimal right) =>
        operation switch
        {
            "" => right, // First operand starts a calculation.
            "+" => left + right,
            "−" => left - right,
            "×" => left * right,
            "÷" => left / right,
            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };
}
