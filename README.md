# Week 3 Calculator — refactoring and unit testing

This project refactors the [Week 2 Windows Forms calculator](https://github.com/prashanttripathi9402-cyber/Week2Calculator/tree/e6f5b401cb43c5dc2c30fc2e9095af0740840e66). Open Calculator.sln in Visual Studio with .NET 10 and the .NET desktop workload. Select Calculator as the startup project.

## Run from the solution directory on Windows

```powershell
dotnet build Calculator.sln -c Release
dotnet test Calculator.UnitTests -c Release --collect:"XPlat Code Coverage"
dotnet run --project Tests -c Release
dotnet run --project Calculator -c Release
```

Calculator.Core and Calculator.UnitTests can also run without Windows Forms using the .NET 10 SDK. From the solution folder run `dotnet test Calculator.UnitTests`. In Visual Studio, use Test Explorer for NUnit and run Tests separately for the button checks.

## Design

- [Engine.cs](Calculator.Core/Engine.cs) handles entry, editing and operator state. Evaluate performs decimal arithmetic without touching the form. Operations run left to right, so 2 + 3 × 4 gives 20.
- [Form1.cs](Calculator/Form1.cs) routes clicks and keyboard commands to the engine and updates the display. C resets everything, CE clears the current number, F9 changes sign and Enter evaluates.
- [EngineTests.cs](Calculator.UnitTests/EngineTests.cs) creates a fresh engine for each NUnit case. The suite covers normal operations, entry boundaries, history, decimal culture, errors and recovery.
- [Button checks](Tests/Program.cs) exercise the original controls through PerformClick on Windows.

## Verified results

The Release build passed with no warnings or errors. NUnit passed 32/32 cases and the separate Windows Forms runner passed 22/22 checks. Coverlet measured 62/63 lines and 82/86 branches in Calculator.Core. The checks overlap and do not validate physical keyboard input or visual layout.

[Download the Word report](Week3Calculator-Report.docx?raw=true)
