# lib

Local folder for what the ports are built with, taken from a Bunny Loader APK. It
stays out of Git: it is generated from the game and licensed with Bunny Loader.

| Path | Used by | Contents |
|---|---|---|
| `BunnyLoader.dll` | The `.csproj` files | The C# API |
| `refs/` | `tools/publish.py` | Every assembly the app compiles a mod against, listed in `references.txt` |
| `compiler/` | `tools/csbuild` | The app's compiler: `BunnyLoader.Compiler.dll` and Roslyn |

To extract them from a Bunny Loader APK:

```bash
python tools/extract_api.py path/to/bunny-loader.apk
```

Everything here belongs to that APK's version, and the packages `publish.py` builds are
compiled against it. Extract from the oldest app version the catalog supports, and again
whenever that version changes.
