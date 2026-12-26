namespace Calculator;

public partial class Form1 : Form
{
    private readonly Engine engine = new();
    public Form1() => InitializeComponent();

    // Every button uses its visible caption as the command.
    private void OnButtonClick(object? sender, EventArgs e)
    {
        if (sender is Button button) Apply(button.Text);
    }

    private void Apply(string command)
    {
        engine.Press(command);
        history.Text = engine.History;
        display.Text = engine.Display;
        display.Font = display.Text.Length > 21 ? smallFont :
            display.Text.Length > 12 ? mediumFont : largeFont;
    }

    private readonly Font largeFont = new("Segoe UI", 30f);
    private readonly Font mediumFont = new("Segoe UI", 18f);
    private readonly Font smallFont = new("Segoe UI", 12f);

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        largeFont.Dispose();
        mediumFont.Dispose();
        smallFont.Dispose();
    }

    // Intercept Enter before a focused button can process it twice.
    protected override bool ProcessCmdKey(ref Message msg, Keys key)
    {
        string? command = key switch
        {
            >= Keys.D0 and <= Keys.D9 => (key - Keys.D0).ToString(),
            >= Keys.NumPad0 and <= Keys.NumPad9 => (key - Keys.NumPad0).ToString(),
            Keys.Add or (Keys.Shift | Keys.Oemplus) => "+",
            Keys.Subtract or Keys.OemMinus => "−",
            Keys.Multiply or (Keys.Shift | Keys.D8) => "×",
            Keys.Divide or Keys.OemQuestion => "÷",
            Keys.Decimal or Keys.OemPeriod => ".",
            Keys.Enter or Keys.Oemplus => "=",
            Keys.Back => "⌫", Keys.Delete => "CE",
            Keys.Escape or Keys.C => "C", Keys.F9 => "±",
            _ => null
        };
        if (command == null) return base.ProcessCmdKey(ref msg, key);
        Apply(command);
        return true;
    }
}
