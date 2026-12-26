# WinForms Calculator Tools

[![CI](https://github.com/kdemirwarehouse/WinForms-Calculator-Tools/actions/workflows/ci.yml/badge.svg)](https://github.com/kdemirwarehouse/WinForms-Calculator-Tools/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![Platform: Windows](https://img.shields.io/badge/platform-Windows-0078D4)
[![License: MIT](https://img.shields.io/badge/license-MIT-green)](LICENSE)

Two C# desktop calculators with Turkish interfaces. Enter two numbers to see the result in the form.

| QuickSum | DecimalCalculator |
| --- | --- |
| **125 + 75 = 200** | **12,5 × 4 = 50,0** |
| ![QuickSum adds 125 and 75](docs/screenshots/integer-addition.png) | ![DecimalCalculator multiplies 12.5 by 4](docs/screenshots/decimal-multiplication.png) |

## Contents

- [What each app does](#what-each-app-does)
- [Features](#features)
- [Keyboard shortcuts](#keyboard-shortcuts)
- [Run locally](#run-locally)
- [Test](#test)
- [Publish and release](#publish-and-release)
- [Architecture](#architecture)
- [Engineering decisions](#engineering-decisions)
- [Roadmap](#roadmap)
- [Öğrenci Bilgileri](#öğrenci-bilgileri)

## What each app does

- **QuickSum** adds signed 32-bit integers and warns when the result exceeds their range.
- **DecimalCalculator** adds, subtracts, multiplies and divides decimal numbers. Decimal input follows Windows regional settings. The example uses a decimal comma.

Both apps show errors in the result panel and select the input that needs correction. Press **Enter** to add or **Esc** to clear both inputs and the result.

## Features

| Feature | Details |
| --- | --- |
| History | The last 50 calculations of each app, kept between sessions |
| Result reuse | Double-click a history entry, or press Enter on it, to use its result as the first number |
| Copy | Copy the latest result with the **Kopyala** button or `Ctrl+Shift+C` |
| Strict input | Misplaced group separators are rejected: with Turkish settings `12.5` is an error, not `125` |
| Themes | Light and dark, following the Windows setting |
| Display | Resizable windows and per-monitor high DPI scaling |
| Accessibility | Full keyboard use, accessible names and screen reader announcements of results |

| Dark theme |
| --- |
| ![DecimalCalculator in dark theme showing a divide-by-zero error](docs/screenshots/dark-theme.png) |

History is stored only on your computer, in `%LOCALAPPDATA%\CalculatorTools`. Use **Geçmişi sil** to delete it.

## Keyboard shortcuts

| Keys | Action |
| --- | --- |
| `Enter` | Add (or reuse the selected history entry) |
| `Esc` | Clear inputs and result |
| `Ctrl+Shift+C` | Copy the latest result |
| `Alt+1`, `Alt+2` | Go to the first or second number |
| `Alt+T` | Topla (add) |
| `Alt+K`, `Alt+A`, `Alt+B` | Çıkar, Çarp, Böl (DecimalCalculator) |
| `Alt+M`, `Alt+Y`, `Alt+Ş` | Temizle (clear), Kopyala (copy), Çıkış (exit) |
| `Alt+L` | Geçmişi sil (clear history) |

## Run locally

Install the .NET 10 SDK on Windows. Run either command from the repository root.

```powershell
dotnet run --project src/QuickSum
dotnet run --project src/DecimalCalculator
```

## Test

```powershell
dotnet test CalculatorTools.slnx
dotnet format CalculatorTools.slnx --verify-no-changes
```

Core tests cover parsing, arithmetic limits and history storage. UI tests drive the real forms on an STA thread, so they need Windows.

## Publish and release

Build a standalone executable that runs without an installed .NET runtime:

```powershell
dotnet publish src/DecimalCalculator -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish/DecimalCalculator
```

Pushing a tag such as `v2.0.0` runs the [release workflow](.github/workflows/release.yml), which tests the solution and attaches zipped builds of both apps to a GitHub release.

## Architecture

```mermaid
graph TD
    QuickSum --> WinForms[CalculatorTools.WinForms]
    DecimalCalculator --> WinForms
    WinForms --> Core[CalculatorTools.Core]
    CoreTests[Core.Tests] -.-> Core
    UiTests[WinForms.Tests] -.-> QuickSum
    UiTests -.-> DecimalCalculator
```

```text
src/
  CalculatorTools.Core/       Parsing, arithmetic, history (no UI dependency)
  CalculatorTools.WinForms/   Shared form, theme and startup
  QuickSum/                   Integer addition app
  DecimalCalculator/          Four-operation decimal app
tests/
  CalculatorTools.Core.Tests/
  CalculatorTools.WinForms.Tests/
```

## Engineering decisions

- **Logic apart from UI.** Calculations return a `CalculationOutcome` instead of touching controls, so they are tested without a window.
- **One shared form.** Each app only declares its title and operations.
- **Layout panels instead of fixed coordinates.** Windows resize and scale cleanly. The forms are written in code, not edited in the Visual Studio designer.
- **Strict build.** Nullable reference types, .NET analyzers and warnings as errors.
- **Reproducible tooling.** `global.json` pins the SDK line and package versions are managed in `Directory.Packages.props`.
- **Safe persistence.** History is written through a temporary file; a damaged or unwritable file never stops the app.

See the [changelog](CHANGELOG.md) and [contribution guide](CONTRIBUTING.md). Released under the [MIT License](LICENSE).

## Roadmap

- English interface alongside Turkish, using resource files
- Chained expressions with operator precedence, such as `2 + 3 × 4`
- History export to CSV
- Installer package and signed releases

## Öğrenci Bilgileri

**Ad Soyad:** Abdulkadir Demir

**Öğrenci Numarası:** 240541007
