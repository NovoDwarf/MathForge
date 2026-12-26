"""Build the MathForge site from Release assemblies and the existing module guides."""

import argparse
import json
import shutil
import subprocess
import tempfile
from pathlib import Path

docs = Path(__file__).resolve().parent
repo = docs.parent
sources = repo / "Sources"

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("version", nargs="?", help="Version displayed in the site header")
parser.add_argument("--verify-examples", action="store_true", help="Compile and run the guide examples")
args = parser.parse_args()

release_projects = (repo / ".github/scripts/release-projects.txt").read_text(encoding="utf-8").splitlines()
projects = [sources / name / (name + ".csproj") for name in release_projects
            if name != "MathForge.Analyzers.CodeFixes"]
framework = "net11.0"
missing = []
for project in projects:
    for extension in (".dll", ".xml"):
        file = project.parent / "bin" / "Release" / framework / (project.stem + extension)
        if not file.is_file():
            missing.append(str(file.relative_to(repo)))
if missing:
    parser.exit(1, "Missing Release documentation inputs:\n  " + "\n  ".join(missing)
                + "\nRun dotnet build MathForge.CI.slnx -c Release -p:GenerateDocumentationFile=true first.\n")

with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    for name in ("index.md", "toc.yml"):
        shutil.copyfile(docs / name, root / name)
    for directory in ("Architecture", "Modules", "Guides", "Concepts", "Getting-Started", "Examples", "theme"):
        # Keep published URLs stable on case-sensitive build agents.
        destination = directory if directory == "Architecture" else directory.lower()
        shutil.copytree(docs / directory, root / destination)
    # DocFX creates the namespace TOC in api/. Preserve a human-written entry point.
    (root / "api").mkdir()
    shutil.copyfile(docs / "reference" / "index.md", root / "api" / "index.md")

    # Use the repository icon rather than the generic DocFX logo.
    (root / "assets").mkdir()
    shutil.copyfile(repo / ".github" / "assets" / "MathForge.png", root / "assets" / "MathForge.png")
    for guide in sources.glob("MathForge.*/README.md"):
        target = root / "modules" / guide.parent.name
        target.mkdir(parents=True)
        shutil.copyfile(guide, target / guide.name)

    # Only use each project's own assembly. Output folders also contain dependency copies.
    assemblies = root / "assemblies"
    assemblies.mkdir()
    for path in projects:
        output = path.parent / "bin" / "Release" / framework
        for extension in (".dll", ".xml"):
            shutil.copyfile(output / (path.stem + extension), assemblies / (path.stem + extension))

        assets = json.loads((path.parent / "obj/project.assets.json").read_text(encoding="utf-8-sig"))
        for name, library in assets["targets"][framework].items():
            if library["type"] != "package":
                continue
            for dll in library.get("compile", {}):
                target = root / "references" / Path(dll).name
                if not dll.endswith(".dll") or target.exists():
                    continue
                relative = Path(assets["libraries"][name]["path"]) / dll
                source = next(Path(folder) / relative for folder in assets["packageFolders"]
                              if (Path(folder) / relative).is_file())
                target.parent.mkdir(exist_ok=True)
                shutil.copyfile(source, target)

    if args.verify_examples:
        # Each entry point builds in its own directory, using the staged DLLs only.
        # Explicit source inclusion prevents the standalone quickstart from being
        # compiled into the guide verification executable.
        for directory in (root / "examples", root / "examples" / "Quickstart"):
            example_project = directory / "Examples.csproj"
            relative_assemblies = "../" * len(directory.relative_to(root).parts) + "assemblies"
            references = "".join(
                f'<Reference Include="{project.stem}"><HintPath>{relative_assemblies}/{project.stem}.dll</HintPath></Reference>'
                for project in projects
            )
            example_project.write_text(
                '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>'
                f'<OutputType>Exe</OutputType><TargetFramework>{framework}</TargetFramework>'
                '<EnableDefaultCompileItems>false</EnableDefaultCompileItems>'
                '</PropertyGroup><ItemGroup><Compile Include="Program.cs" />'
                + references + '</ItemGroup></Project>',
                encoding="utf-8",
            )
            if directory.name == "Quickstart":
                result = subprocess.run(
                    ["dotnet", "run", "--project", str(example_project), "-c", "Release"],
                    cwd=root, check=True, stdout=subprocess.PIPE, text=True,
                )
                print(result.stdout.strip())
                if result.stdout.strip().splitlines()[-1] != "15":
                    raise RuntimeError("Quickstart produced an unexpected result.")
            else:
                subprocess.run(["dotnet", "run", "--project", str(example_project), "-c", "Release"],
                               cwd=root, check=True)

    config = json.loads((docs / "docfx.json").read_text(encoding="utf-8"))
    config["build"]["output"] = str(root / "site")
    if args.version:
        config["build"]["globalMetadata"]["_appName"] = "MathForge " + args.version
    manifest = root / "docfx.json"
    manifest.write_text(json.dumps(config), encoding="utf-8")
    tools = json.loads((docs / "dotnet-tools.json").read_text(encoding="utf-8"))
    docfx_version = tools["tools"]["docfx"]["version"]
    subprocess.run(["dotnet", "tool", "exec", f"docfx@{docfx_version}", "--", str(manifest)],
                   cwd=docs, check=True)

    # Publish only a successful fresh build. An incremental output directory can
    # retain HTML for removed or renamed APIs, including obsolete search targets.
    output = docs / "_site"
    if output.exists() and (output.resolve() != output or not (output / "manifest.json").is_file()):
        raise RuntimeError(f"Refusing to replace non-generated documentation output: {output}")

    publish = Path(tempfile.mkdtemp(prefix=".docfx-publish-", dir=docs)).resolve()
    if publish.parent != docs:
        raise RuntimeError(f"Unexpected documentation staging directory: {publish}")
    fresh = publish / "fresh"
    previous = publish / "previous"
    published = False
    try:
        shutil.copytree(root / "site", fresh)
        if output.exists():
            output.rename(previous)
        try:
            fresh.rename(output)
            published = True
        except OSError:
            if previous.exists():
                previous.rename(output)
            raise
    finally:
        # If rollback itself fails, retain the previous site for manual recovery.
        if published or not previous.exists():
            shutil.rmtree(publish)
        else:
            print(f"Previous documentation retained at {previous}")