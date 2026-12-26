namespace Calculator.UnitTests;

public class EngineTests
{
    private Engine engine = null!;

    [SetUp]
    public void CreateCalculator() => engine = new Engine();

    private void PressKeys(string sequence)
    {
        foreach (char key in sequence) engine.Press(key.ToString());
    }

    [TestCase("12+8=", "20")]
    [TestCase("3−9=", "-6")]
    [TestCase("7×6=", "42")]
    [TestCase("9÷4=", "2.25")]
    [TestCase("0÷7=", "0")]
    [TestCase(".1+.2=", "0.3")]
    [TestCase("2+3×4=", "20")]
    [TestCase("7÷2=×2=", "7")]
    [TestCase("4±×2=", "-8")]
    [TestCase("3+±4=", "-1")]
    public void ArithmeticUsesRunningResult(string keys, string expected)
    {
        PressKeys(keys);
        Assert.That(engine.Display, Is.EqualTo(expected));
    }

    [TestCase("1..5+2=", "3.5")]
    [TestCase("0005", "5")]
    [TestCase(".", "0.")]
    [TestCase("±5±", "5")]
    [TestCase("123⌫", "12")]
    [TestCase("1⌫", "0")]
    [TestCase("1±⌫", "0")]
    [TestCase("12345678901234567", "1234567890123456")]
    [TestCase("1.2345678901234567", "1.234567890123456")]
    [TestCase("4+2=9", "9")]
    [TestCase("2+9C3=", "3")]
    [TestCase("5+=", "5")]
    [TestCase("7+×2=", "14")]
    [TestCase("7+⌫2=", "9")]
    [TestCase("4?2", "42")]
    public void EntryRulesPreserveValidInput(string keys, string expected)
    {
        PressKeys(keys);
        Assert.That(engine.Display, Is.EqualTo(expected));
    }

    [Test]
    public void ClearEntryKeepsPendingAddition()
    {
        PressKeys("9+8");
        engine.Press("CE"); // Clear only the second operand.
        Assert.That(engine.Display, Is.EqualTo("0"));
        Assert.That(engine.History, Is.EqualTo("9 +"));
        PressKeys("2=");
        Assert.That(engine.Display, Is.EqualTo("11"));
    }

    [Test]
    public void ReplacementUpdatesHistoryUntilEquals()
    {
        PressKeys("7+×");
        Assert.That(engine.History, Is.EqualTo("7 ×"));
        PressKeys("2=");
        Assert.That(engine.History, Is.Empty);
    }

    [TestCase("8÷0=", "Cannot divide by zero")]
    [TestCase("0÷0=", "Cannot divide by zero")]
    [TestCase("9999999999999999×9999999999999999=", "Number too large")]
    public void ErrorBlocksOperatorsUntilNewInput(string keys, string message)
    {
        PressKeys(keys);
        Assert.That(engine.Display, Is.EqualTo(message));
        PressKeys("+=");
        Assert.That(engine.Display, Is.EqualTo(message));
        Assert.That(engine.History, Is.EqualTo("Press C or enter a number"));
        PressKeys("3+2=");
        Assert.That(engine.Display, Is.EqualTo("5"));
        Assert.That(engine.History, Is.Empty);
    }

    [Test]
    public void ClearRestoresInitialStateAfterError()
    {
        PressKeys("0÷0=C");
        Assert.That(engine.Display, Is.EqualTo("0"));
        Assert.That(engine.History, Is.Empty);
    }

    [Test, SetCulture("fr-FR")]
    public void DecimalPointWorksInCommaCulture()
    {
        PressKeys("1.5+2=");
        Assert.That(engine.Display, Is.EqualTo("3.5"));
    }
}
