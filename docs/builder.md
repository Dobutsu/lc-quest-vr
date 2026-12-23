# LC Quest Builder: the players' builder

_Started 2026-10-24, from the builder of the REPO port ([repo-quest-vr](https://github.com/Dobutsu/repo-quest-vr), its docs/builder.md has the design in full: the
window, downloads, Unity through the Hub, the Windows specifics, updates, installing and uninstalling)._ A Windows
program that builds the Quest version of Lethal Company from the player's own copy of the game: the player runs
`LCQuestBuilder.exe`, it finds the game, downloads what it needs, builds the APK and installs it on the headset. The
players' instructions are `builder/release/README.txt` (in the zip). Our builds on the Mac keep using the scripts (or
`QuestBuilder.Cli build` for testing the pipeline).

**Mac version (Apple Silicon, from 2026-11-18, not yet released):** `LCQuestBuilder.app`, ported from REPO's builder
together with REPO's, where its docs/builder.md describes it: the game through SteamCMD (`Game/SteamCmd.cs`, into
`<workspace>/game/Lethal Company`), Unity Hub from Unity's Mac feed, an ad-hoc signed bundle that re-signs itself on
update, `builder/release/README-mac.txt`. The Steam bridge stays a Windows program, so a Mac player who joins Online
games needs a Windows PC for it (README-mac says so). Checked here: the .app builds, opens and renders; a made-up
SteamCMD account ends in "Steam refused the login". Not yet: a full build from the .app.

## What differs from REPO's

**The pipeline** (`builder/QuestBuilder.Core/Pipeline`) follows this port's scripts:

| Step | What it does | Script it follows |
|---|---|---|
| export | AssetRipper on the game, then on a minimal game folder with LCVR.dll and LCVR's two asset bundles | export.sh, export-lcvr.sh |
| bake | HarmonyBaker for Android: LCVR's patches, the Android overrides of LCVR.Standalone, BepInEx's 0Harmony rewritten, Input System hooked at call sites | bake.sh all android |
| project | the export + baked DLLs, LCVR's assets and runtime, package swap, LCVR shaders, package patches, HDRP shim, assembly renames, scenes, textures, our native libraries, shaders and scripts | make-project.sh |
| unity | `LCQuest.Editor.QuestBuild.Prepare`, then `.BuildApk` | build-apk.sh |
| pico | ovrport on the Quest APK | make-pico.sh |

Checked on 2026-10-24: the builder's export, bake and project steps on the Mac, run on the same export as
`make-project.sh`, give a byte-identical project (Library aside).

**The kit** (`scripts/make-kit.sh` → `work/kit`, ~2 MB): scripts, unity-tools, LCVR.dll with patches/lcvr,
LCVR.Standalone.dll, `LCQuest.Runtime.dll` (unity-tools/Runtime compiled outside Unity: the HDRP shim keeps what it
uses), and our arm64 `libopus.so` and `libAudioPluginDissonance.so`, so a player needs neither the NDK nor the .NET
SDK. LCVR's asset bundles come from the LCVR 1.5.0 release the builder downloads (GitHub), not from the kit.

**No Steam client part:** REPO's builder carried SteamShim/SteamKit2 and warned about the account; here the headset runs
in LAN mode, and Online lobbies go through the Steam bridge (`tools/SteamBridge`, a separate download on the release
page, docs/multiplayer.md). The window's note on playing with friends says so.

**The HDRP shim on a first build:** `make-project.sh` scans our runtime code only once a Library exists (it compiles
it against Unity's package assemblies). The builder scans the prebuilt DLL every time; without it a first build's
shim missed HdrpBridge's members (`fadeDistance`, `volumetricDimmer`...) and the scripts did not compile.

## Releasing

`scripts/release.sh <version>` (from the REPO port): the kit, the tools zips and the window for win-x64 (exe) and
osx-arm64 (.app, zipped with `ditto`), signed `latest.json`. Release key: `~/.config/lcquest/release-signing-key.pem` (made on the first release; back it up), public
half `builder/release-public-key.txt`. Before anything goes public: `scripts/publish_check.py` on the tree, the history
that is pushed, and the zips (it needs `work/game` or `--game`).

**Published 2026-10-24:** the public repository https://github.com/Dobutsu/lc-quest-vr (GPL-3.0; one fresh commit,
the full history stays in the private lc-quest) and v0.1.0 as a pre-release with the builder and the Steam bridge. The
public history is made from this repository's tree (a clone, `git checkout --orphan`, one commit as
`39274204+Dobutsu@users.noreply.github.com`) after `publish_check.py --history` passes. Not written to: Zeekerss or
DaXcess (the author's decision). Open: a full build on Windows.

**v0.1.1, 2026-10-25:** LCVR patches 0008 (forearm twist) and 0009 (Quest controller bindings). Published as a regular
release, not a pre-release: builders look for `releases/latest/download/latest.json`, and GitHub's "latest" skips
pre-releases (with only v0.1.0 that URL was a 404, so 0.1.0 never saw an update). An update to the public repository:
clone it, replace its tree with `git archive HEAD` of this repository (keep the `external/LCVR` gitlink:
`git reset HEAD external/LCVR`), `publish_check.py` on the tree and `--history`, one commit as the noreply address.

**Mirror, 2026-10-28:** a player in Russia waited forever on bepinex.baselib from nuget.bepinex.dev (Cloudflare; the
connection opens, then no data). Downloads now give up on a connection after 45 s without data (`Downloader.StallTimeout`)
and try the pin's `mirrors` (kit.json, NuGet packages only so far). The copies live in the public repository's
pre-release `mirror` (a pre-release, so `releases/latest` still points at the builder); a new pinned file is added there
with `gh release upload mirror <file> -R Dobutsu/lc-quest-vr`.

**v0.1.2, 2026-10-28:** the stalled-download fix and the mirror above; the APK is unchanged.

**v0.1.3, 2026-10-28:** scripts give dnfile the DLL's bytes, not its path: pefile maps a file it opens by path and keeps
the mapping until a full gc, and Windows cannot delete a mapped file (package_swap.py, WinError 32 on a player's build).

**v0.1.4, 2026-10-29:** no `defaultCursor` in the Quest project: the editor on Windows applies it at startup, the
Android import of ItStealsCursor is no valid cursor, and the logged error failed the LCVR bundle build. Unity's logs are
read shared (`FileOps.ReadSharedText`): the exiting editor still holds them.
