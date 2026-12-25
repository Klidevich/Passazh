"""Build the Passazh alpha using a clean copy of Tushonka Mapping SDK. Does not install into SPT."""
from pathlib import Path
import argparse, gzip, hashlib, json, os, shutil, subprocess, sys, zipfile

ROOT = Path(__file__).resolve().parent
TEMP = ROOT / ".build"
PRJ = TEMP / "Unity"
DIST = ROOT / "dist"
SDK_COMMIT = "033b527ba28908ae962da89d72622154215090f1"
UNITY = "2022.3.43f1"
VERSION = "0.5.1"
PREFIX = "Passazh-" + VERSION + "-alpha"
SDK_FILES = ("Audio", "Files", "Index", "Models", "Scripts", "TypeTrees")
PLUGIN_FILES = ("anchors63.tsv", "placement.json", "requests.txt", "scene-links.tsv",
                "SDK-LICENSE", "surface63.tsv", "wet63.tsv")
BUNDLES = ("passazh.bundle", "passazh_scenes.bundle", "passazh_audio/passazh.audiobakedata")

def require(condition, message):
    if not condition:
        raise RuntimeError(message)

def read(file):
    return json.loads(file.read_bytes())

def sha(file):
    with file.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()

def run(*cmd, cwd=ROOT):
    subprocess.run([str(x) for x in cmd], cwd=cwd, check=True)

def write_json(path, data):
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

def materialize():
    assets = PRJ / "Assets"
    for entry in read(ROOT / "Packed/index.json"):
        target = (assets / entry["file"]).resolve()
        require(target.is_relative_to(assets.resolve()), "Invalid packed path")
        target.parent.mkdir(parents=True, exist_ok=True)
        for part in entry["parts"]:
            source = (ROOT / "Packed" / part).resolve()
            require(source.is_relative_to((ROOT / "Packed").resolve()), "Invalid part name")
            # Each file is stored as one independent gzip stream.
            require(len(entry["parts"]) == 1, "Unsupported split stream")
            with gzip.open(source, "rb") as compressed, target.open("xb") as expanded:
                shutil.copyfileobj(compressed, expanded, 1024 * 1024)
        require(target.stat().st_size == entry["length"] and sha(target) == entry["sha256"],
                "Corrupt Unity asset " + entry["file"])

def prepare(sdk):
    commit = subprocess.check_output(["git", "-C", str(sdk), "rev-parse", "HEAD"], text=True).strip()
    require(commit == SDK_COMMIT, "Use Tushonka Mapping SDK tag 1.9.3 at " + SDK_COMMIT)
    src = sdk / "Unity/TushonkaMappingSDK"
    require((src / "Assets/TarkovSDK/Editor/TarkovMapBuilder.cs").is_file(), "Missing SDK project")
    require(not PRJ.exists() and not (TEMP / "readers").exists() and not (TEMP / "bundles").exists(),
            "Use a fresh checkout or move the previous .build folder aside before rebuilding.")
    TEMP.mkdir(exist_ok=True)
    for name in ("Packages", "ProjectSettings", "Assets/TarkovSDK", "Assets/Resources"):
        shutil.copytree(src / name, PRJ / name)
    for name in ("TarkovSDK.meta", "Resources.meta"):
        shutil.copy2(src / "Assets" / name, PRJ / "Assets" / name)
    shutil.copytree(ROOT / "Assets", PRJ / "Assets", dirs_exist_ok=True)
    shutil.copy2(ROOT / "tools/PassazhBuild.cs", PRJ / "Assets/Editor")
    shutil.copy2(ROOT / "tools/PassazhContacts.cs", PRJ / "Assets/Editor")
    materialize()
    readers = TEMP / "readers"
    readers.mkdir()
    for key in SDK_FILES:
        name = "TarkovGame" + key + ".cs"
        text = (src / "Assets/TarkovSDK/Editor" / name).read_text(encoding="utf-8-sig")
        (readers / name).write_text(text, encoding="utf-8", newline="\n")
    run("git", "apply", "--no-index", "--directory=.build/readers", "tools/TarkovGameModels.patch")
    require("Normal27" in (readers / "TarkovGameModels.cs").read_text(encoding="utf-8"),
            "The local SDK reader patch was not applied")

def unity_build(editor):
    log = TEMP / "unity.log"
    print("Unity import and SDK build. Log:", log, flush=True)
    run(editor, "-batchmode", "-nographics", "-quit", "-projectPath", PRJ, "-buildTarget",
        "Win64", "-executeMethod", "PassazhBuild.Build", "-logFile", log)
    data = log.read_text(encoding="utf-8-sig", errors="replace")
    require("PASSAZH 0.5.1 BUILT" in data and "Shader error in" not in data and "error CS" not in data,
            "Incomplete Unity build. Inspect " + str(log))
    print(next(s for s in data.splitlines() if s.startswith("PASSAZH CHECK")))

def runtime(game):
    run("dotnet", "build", "Runtime/Passage.csproj", "-c", "Release", "-p:GameRoot=" + str(game),
        "--nologo", "-v:q")

def package():
    maps = TEMP / "bundles/maps"
    export = read(maps / "passazh/sdk_export.json")
    require(export["MapId"] == "passazh" and len(export["SpawnPointParams"]) == 11 and
            len(export["Exits"]) == 3, "Unexpected SDK map or spawn markers")
    export["LootSpawns"] = read(ROOT / "Server/LootSpawns.json")
    require(len({x["Id"] for x in export["LootSpawns"]}) == len(export["LootSpawns"]) == 37,
            "Unexpected or duplicate loot markers")
    write_json(TEMP / "sdk_export.json", export)
    files = {}
    server = "SPT_Runtime/user/mods/CustomMapLoader/maps/passazh/"
    for name in ("base.json", "locale.json", "menu.json"):
        files[server + name] = ROOT / "Server" / name
    files[server + "sdk_export.json"] = TEMP / "sdk_export.json"
    for name in BUNDLES:
        files["BepInEx/plugins/CustomMapLoader/bundles/maps/" + name] = maps / name
    plugin = "BepInEx/plugins/Passage/"
    files[plugin + "Passage.Runtime.dll"] = ROOT / "Runtime/bin/Release/netstandard2.1/Passage.Runtime.dll"
    for name in PLUGIN_FILES:
        files[plugin + name] = ROOT / "Data" / name
    require(len(files) == 15 and all(f.is_file() and f.stat().st_size for f in files.values()),
            "Missing build outputs")
    DIST.mkdir(exist_ok=True)
    package = DIST / (PREFIX + ".zip")
    require(not package.exists(), "Move the existing ZIP before packaging again")
    with zipfile.ZipFile(package, "x", zipfile.ZIP_DEFLATED, compresslevel=5) as archive:
        for name, file in sorted(files.items()):
            archive.write(file, name)
    with zipfile.ZipFile(package) as archive:
        require(set(archive.namelist()) == set(files) and archive.testzip() is None, "ZIP check failed")
    write_json(DIST / "files.json", {name: sha(file) for name, file in sorted(files.items())})
    (DIST / "SHA256SUMS.txt").write_text(sha(package) + "  " + package.name + "\n", encoding="ascii")
    print("Verified 15 files:", package)

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", type=Path, required=True, help="Root of the Tushonka Mapping SDK Git checkout")
    parser.add_argument("--game", type=Path, required=True, help="Local SPT installation with BepInEx")
    parser.add_argument("--unity", type=Path, default=Path(os.environ.get("ProgramFiles", "C:/Program Files")) /
                        "Unity/Hub/Editor" / UNITY / "Editor/Unity.exe")
    parser.add_argument("--prepare-only", action="store_true", help="Create a disposable editor project and stop")
    args = parser.parse_args()
    require(sys.version_info >= (3, 11), "Python 3.11 or newer is required")
    require((args.game / "EscapeFromTarkov_Data/Managed/Assembly-CSharp.dll").exists()
            and (args.game / "BepInEx/core/BepInEx.dll").exists(), "Invalid SPT installation")
    require(args.prepare_only or args.unity.is_file(), "Use --unity to specify Unity.exe")
    prepare(args.sdk.resolve())
    if args.prepare_only:
        print("Prepared project:", PRJ)
        return
    runtime(args.game.resolve())
    unity_build(args.unity.resolve())
    package()

if __name__ == "__main__":
    main()
