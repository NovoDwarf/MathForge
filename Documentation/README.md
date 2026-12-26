# MathForge documentation

The documentation site is generated with the pinned DocFX tool from conceptual Markdown, package README files and Release assemblies with C# XML documentation.

## Build and preview

From the repository root, using the .NET 10 and 11 SDKs and Python 3:

```sh
dotnet build MathForge.CI.slnx -c Release -p:GenerateDocumentationFile=true
cd Documentation
dotnet tool restore
python build.py --verify-examples
python -m http.server 8080 --bind 127.0.0.1 --directory _site
```

Open [the local preview](http://127.0.0.1:8080/). Use `python3` on systems where Python 3 is installed under that command.

The build uses the .NET 11 assemblies of the runtime projects included in `.github/scripts/release-projects.txt` for reference generation. The same list controls package creation. Deferred modules remain accessible as package guides but have no member-level API reference in this site. The example verification compiles and executes the guide examples and the standalone quickstart against those assemblies. Generated files under `_site` are ignored by Git.

For the documentation structure, style and XML contracts, see [Writing and building documentation](Architecture/Documentation.md). The [documentation workflow](../.github/workflows/documentation.yml) builds and verifies the current `dev` documentation without publishing it. The [release workflow](../.github/workflows/release.yml) publishes documentation to [GitHub Pages](https://novodwarf.github.io/MathForge/) only for stable version tags such as `v1.1.0`; release candidates do not replace the stable site.
