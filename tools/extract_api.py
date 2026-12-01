#!/usr/bin/env python3
"""Extracts from a Bunny Loader APK what the ports are built with, into lib/.

  lib/BunnyLoader.dll  the API the .csproj files reference
  lib/refs/            every assembly the app compiles a mod against (references.txt)
  lib/compiler/        the app's own compiler (BunnyLoader.Compiler and Roslyn)

publish.py compiles each port with lib/compiler/ against lib/refs/, so the
package carries the same .dll the app would build on the phone.

Usage: python tools/extract_api.py <bunny-loader.apk>
"""
import hashlib
import pathlib
import shutil
import sys
import zipfile

ROOT = pathlib.Path(__file__).resolve().parent.parent
LIB = ROOT / "lib"
DOTNET = "assets/dotnet/"
REFERENCES = "references.txt"
COMPILER = ("BunnyLoader.Compiler.dll", "Microsoft.CodeAnalysis.dll", "Microsoft.CodeAnalysis.CSharp.dll")


def read(apk: zipfile.ZipFile, name: str) -> bytes:
    try:
        return apk.read(DOTNET + name)
    except KeyError:
        sys.exit(f"{DOTNET}{name} is not in this APK; it must be version 0.5.14 or newer.")


def fresh(folder: pathlib.Path) -> pathlib.Path:
    if folder.exists():
        shutil.rmtree(folder)
    folder.mkdir(parents=True)
    return folder


def main():
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    with zipfile.ZipFile(sys.argv[1]) as apk:
        listing = read(apk, REFERENCES)
        names = [line.strip() for line in listing.decode("utf-8").splitlines()
                 if line.strip() and not line.startswith("#")]
        api = read(apk, "BunnyLoader.dll")

        LIB.mkdir(exist_ok=True)
        (LIB / "BunnyLoader.dll").write_bytes(api)

        refs = fresh(LIB / "refs")
        (refs / REFERENCES).write_bytes(listing)
        for name in names:
            (refs / name).write_bytes(read(apk, name))

        compiler = fresh(LIB / "compiler")
        for name in COMPILER:
            (compiler / name).write_bytes(read(apk, name))

    print(f"lib/BunnyLoader.dll: {len(api)} bytes, sha256 {hashlib.sha256(api).hexdigest()}")
    print(f"lib/refs/: {len(names)} references")
    print(f"lib/compiler/: {', '.join(COMPILER)}")


if __name__ == "__main__":
    main()
