using Calculator;
class Tests
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var form = new Form1 { ShowInTaskbar = false, Opacity = 0 };
        form.Show();
        var buttons = form.Controls.OfType<Button>().ToDictionary(b => b.Text);
        var display = form.Controls["display"];
        (string keys,string expected)[] cases = {
            ("12+8=", "20"), ("3−9=", "-6"), ("7×6=", "42"), ("9÷4=", "2.25"),
            ("1..5+2=", "3.5"), (".1+.2=", "0.3"), ("8÷0=", "Cannot divide by zero"),
            ("8÷0=3+2=", "5"), ("0÷0=C", "0"), ("2+3×4=", "20"), ("7+×2=", "14"),
            ("9+8E2=", "11"), ("123⌫", "12"), ("4±×2=", "-8"), ("0005", "5"),
            ("5+=", "5"), ("4+2=9", "9"), ("12345678901234567", "1234567890123456"),
            ("9999999999999999×9999999999999999=", "Number too large"),
            ("2+9C3=", "3"), ("7÷2=×2=", "7"), ("1⌫", "0")
        };
        foreach (var (keys,expected) in cases)
        {
            buttons["C"].PerformClick();
            foreach (char key in keys) buttons[key == 'E' ? "CE" : key.ToString()].PerformClick();
            if (display.Text != expected) throw new Exception($"{keys} gave {display.Text}, expected {expected}");
        }
        Console.WriteLine($"{cases.Length} tests passed.");
        form.Close();
    }
}
