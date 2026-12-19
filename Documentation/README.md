# Building the MathForge documentation

Install the .NET 10 and 11 SDKs and Python 3. Run these commands from the repository root.

```sh
dotnet build MathForge.CI.slnx -c Release -p:GenerateDocumentationFile=true
cd Documentation
dotnet tool restore
python build.py
python -m http.server 8080 --bind 127.0.0.1 --directory _site
```

Open [the local preview](http://127.0.0.1:8080/). On Linux, use `python3` if needed.

Edit module guides in `Sources/MathForge.*/README.md` and register new guides in `modules/toc.yml`. The build stages these guides and the architecture notes in a temporary directory. DocFX reads the .NET 11 assemblies and XML comments for projects in the CI solution's Sources folder. Generated files go to `_site`.

The [release workflow](../.github/workflows/release.yml) builds the site after package publication and deploys to [GitHub Pages](https://novodwarf.github.io/MathForge/). Stable tags and release candidates update the same URL. Pass a tag to preview the version label locally, for example `python build.py v1.1.0-rc.3`.
