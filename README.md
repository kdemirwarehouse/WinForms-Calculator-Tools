# WinForms Calculator Tools

Two C# desktop calculators with Turkish interfaces for Windows.

- **QuickSum** adds two signed 32-bit integers and reports overflow.
- **DecimalCalculator** supports addition, subtraction, multiplication and division with decimal inputs. It warns on division by zero.

## Examples

| QuickSum | DecimalCalculator |
| --- | --- |
| ![QuickSum adds 125 and 75 to get 200](docs/screenshots/integer-addition.png) | ![DecimalCalculator multiplies 12.5 by 4 to get 50](docs/screenshots/decimal-multiplication.png) |

Both examples use fictional names. The decimal example uses a comma as the decimal separator.

## Run locally

Install the .NET 10 SDK on Windows. Run either command from the repository root.

```powershell
dotnet run --project src/QuickSum
dotnet run --project src/DecimalCalculator
```

Enter a name and two numbers, then select an operation. Decimal input follows your Windows regional settings. The password field is unused and can be left blank.
