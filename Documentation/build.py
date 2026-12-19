"""Build the MathForge site from Release assemblies and the existing module guides."""

import json
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path
from xml.etree import ElementTree

docs = Path(__file__).resolve().parent
repo = docs.parent
sources = repo / "Sources"

with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    for name in ("index.md", "toc.yml"):
        shutil.copyfile(docs / name, root / name)
    shutil.copytree(docs / "Architecture", root / "Architecture")
    shutil.copytree(docs / "modules", root / "modules")
    for guide in sources.glob("MathForge.*/README.md"):
        target = root / "modules" / guide.parent.name
        target.mkdir(parents=True)
        shutil.copyfile(guide, target / guide.name)

    # Only use each project's own assembly. Output folders also contain dependency copies.
    assemblies = root / "assemblies"
    assemblies.mkdir()
    solution = ElementTree.parse(repo / "MathForge.CI.slnx")
    for project in solution.findall("./Folder[@Name='/Sources/']/Project"):
        path = repo / project.attrib["Path"]
        output = path.parent / "bin" / "Release" / "net11.0"
        for extension in (".dll", ".xml"):
            shutil.copyfile(output / (path.stem + extension), assemblies / (path.stem + extension))

        assets = json.loads((path.parent / "obj/project.assets.json").read_text(encoding="utf-8-sig"))
        for name, library in assets["targets"]["net11.0"].items():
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

    config = json.loads((docs / "docfx.json").read_text(encoding="utf-8"))
    config["build"]["output"] = str(docs / "_site")
    if len(sys.argv) > 1:
        config["build"]["globalMetadata"]["_appName"] = "MathForge " + sys.argv[1]
    manifest = root / "docfx.json"
    manifest.write_text(json.dumps(config), encoding="utf-8")
    subprocess.run(["dotnet", "tool", "run", "docfx", "--", str(manifest)], cwd=docs, check=True)
