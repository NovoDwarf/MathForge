# MathForge.Tests.Analyzers

Roslyn workspace tests run MFA001 on consumer code, apply the suggested code action and compile the result. Negative cases cover missing or unrelated helpers, changes to exception arguments and guards containing comments or alternate branches.

```sh
dotnet test Tests/MathForge.Tests.Analyzers -c Release
```
