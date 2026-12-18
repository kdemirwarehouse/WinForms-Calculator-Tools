# WinForms Calculator Tools

Two C# desktop calculators with Turkish interfaces. Enter two numbers to see the result in the form.

| QuickSum | DecimalCalculator |
| --- | --- |
| **125 + 75 = 200** | **12,5 × 4 = 50,0** |
| ![QuickSum adds 125 and 75](docs/screenshots/integer-addition.png) | ![DecimalCalculator multiplies 12.5 by 4](docs/screenshots/decimal-multiplication.png) |

## What each app does

- **QuickSum** adds signed 32-bit integers and warns when the result exceeds their range.
- **DecimalCalculator** adds, subtracts, multiplies and divides decimal numbers. Decimal input follows Windows regional settings. The example uses a decimal comma.

Both apps show errors in the result panel and select the input that needs correction. Press **Enter** to add or **Esc** to clear both inputs and the result.

## Run locally

Install the .NET 10 SDK on Windows. Run either command from the repository root.

```powershell
dotnet run --project src/QuickSum
dotnet run --project src/DecimalCalculator
```
