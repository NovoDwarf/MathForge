#!/usr/bin/env bash
set -euo pipefail

version_args=()
if [[ $# -gt 0 ]]; then
  version_args=(-p:Version="$1")
fi

projects=(
  MathForge.Core MathForge.Hashing MathForge.Mathematics MathForge.Measurements
  MathForge.Random MathForge.Numerical MathForge.Optimization MathForge.Statistics
  MathForge.Algorithms MathForge.Cryptography MathForge.Graphics MathForge.Graphs
  MathForge.Physics MathForge.Probability MathForge.StochasticProcesses
  MathForge.Procedural MathForge.Nonsense MathForge.Analyzers.CodeFixes
)
for project in "${projects[@]}"; do
  dotnet pack "Sources/$project/$project.csproj" -c Release -o "${GITHUB_WORKSPACE:-$PWD}/packages" "${version_args[@]}" -p:GeneratePackageOnBuild=false -p:ContinuousIntegrationBuild=true -warnaserror:NU5104
done
