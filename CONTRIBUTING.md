# Contributing

1. Create a branch from `main`.
2. Make the change and add or update tests.
3. Run the same checks as CI:

   ```powershell
   dotnet format CalculatorTools.slnx --verify-no-changes
   dotnet test CalculatorTools.slnx
   ```

4. Write commit messages in the [Conventional Commits](https://www.conventionalcommits.org/) style
   (`feat:`, `fix:`, `docs:` …) and open a pull request.

Calculation rules belong in `CalculatorTools.Core`, which has no UI dependency.
Interface text is Turkish.
