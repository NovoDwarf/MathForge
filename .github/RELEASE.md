# Releases

All published packages share one version. A tag such as `v1.1.0-rc.1` or `v1.1.0` triggers CI, packaging, and publication to nuget.org and GitHub Packages. The tag supplies the package version; do not reuse an existing version.

The release workflow publishes Core, Cryptography, Graphs, Mathematics, Optimization, Physics, Processing, Random, and Statistics. All are educational, evolving libraries; a passing build is not a guarantee of mathematical correctness.

Numerical, Probability, and Procedural remain in CI but are excluded from publication while public operations are incomplete or return placeholder results. Graphics depends on Probability and is also excluded. Compression, MachineLearning, and System are empty; StochasticProcesses is unfinished. The analyzer, code-fix, and generator projects are internal build tools and are not currently packaged for NuGet consumers.

Configure the GitHub `release` environment and `NUGET_USER` secret, and register this workflow as a trusted publisher on nuget.org. GitHub Packages uses `GITHUB_TOKEN`. Do not create a release tag until the merge and registry configuration are ready.
