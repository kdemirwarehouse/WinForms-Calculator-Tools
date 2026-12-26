# Changelog

This project follows [Semantic Versioning](https://semver.org/) and the
[Keep a Changelog](https://keepachangelog.com/) format.

## [2.0.0] - 2026-12-26

### Added

- Calculation history (last 50 entries per app), saved between sessions.
- Reuse of an earlier result by double-clicking it or pressing Enter.
- Copy result button and `Ctrl+Shift+C` shortcut.
- Keyboard mnemonics, accessible names and screen reader announcements.
- Dark theme that follows Windows, and per-monitor high DPI support.
- Resizable windows.
- Unit and UI tests, CI and release workflows, Dependabot.

### Changed

- Calculation logic moved to `CalculatorTools.Core`; the shared UI moved to `CalculatorTools.WinForms`.
- Warnings are treated as errors and formatting is checked in CI.

### Fixed

- Misplaced group separators are rejected. With Turkish regional settings, `12.5` was previously read as `125`.
