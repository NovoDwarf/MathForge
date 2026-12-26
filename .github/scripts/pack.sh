#!/usr/bin/env bash
set -euo pipefail

version_args=()
if [[ $# -gt 0 ]]; then
  version_args=(-p:Version="$1")
fi

# Keep package publication and the runtime API reference on the same release scope.
mapfile -t projects < "$(dirname "${BASH_SOURCE[0]}")/release-projects.txt"
for project in "${projects[@]}"; do
  dotnet pack "Sources/$project/$project.csproj" -c Release -o "${GITHUB_WORKSPACE:-$PWD}/packages" "${version_args[@]}" -p:GeneratePackageOnBuild=false -p:ContinuousIntegrationBuild=true -warnaserror:NU5104
done
