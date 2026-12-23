namespace LCQuest.Builder.App.Localization;

/// <summary>The window's texts by key: English here, Russian in Strings.Ru.cs (both must have the same keys)</summary>
internal static partial class Strings
{
    public static readonly IReadOnlyDictionary<string, string> En = new Dictionary<string, string>
    {
        ["app.subtitle"] = "Builds Lethal Company for Meta Quest 2 / 3 and Pico 4 from your own copy of the game",
        ["app.version"] = "version {0}",
        ["lang.tooltip"] = "Interface language",
        ["unit.gb"] = "{0} GB",
        ["unit.mb"] = "{0} MB",

        ["common.cancel"] = "Cancel",
        ["common.close"] = "Close",
        ["common.ok"] = "OK",
        ["common.tryAgain"] = "Try again",
        ["common.license"] = "License",
        ["common.details"] = "Details",
        ["common.unknown"] = "unknown",
        ["common.checking"] = "Checking…",

        ["startup.failed"] = "The builder could not start: {0}",

        ["banner.update.title"] = "Version {0} is available",
        ["banner.update.button"] = "Update now",
        ["banner.update.downloading"] = "Downloading the update… {0}",
        ["banner.gameChanged"] = "The game was updated. Rebuild the APK to keep playing with friends on PC.",
        ["banner.builderChanged"] = "This is a new version of the builder. Rebuild the APK to get its fixes.",
        ["banner.untested"] =
            "This game version ({0}) has not been tested with this builder. Check for a builder update before building.",

        ["game.title"] = "Game folder",
        ["game.notFound"] = "Not found. Choose the folder with Lethal Company.exe.",
        ["game.version"] = "Version: {0}",
        ["game.tested"] = "tested with this builder",
        ["game.untested"] = "not tested with this builder",
        ["game.choose"] = "Choose folder…",
        ["game.pickerTitle"] = "Choose the Lethal Company folder (the one with Lethal Company.exe)",

        ["ws.title"] = "Working folder",
        ["ws.about"] = "Downloads, the Unity project and the APK are kept here.",
        ["ws.space"] = "Free: {0} · needed: about {1}",
        ["ws.spaceUnknown"] = "Free space: unknown",
        ["ws.spaceLow"] = "Not enough free space for the build.",
        ["ws.change"] = "Change…",
        ["ws.pickerTitle"] = "Choose the working folder",

        ["problem.folder-missing"] = "This folder does not exist.",
        ["problem.folder-not-game"] =
            "This is not the game's folder. Choose the folder with Lethal Company.exe (in Steam: right-click Lethal Company → Manage → " +
            "Browse local files).",
        ["problem.workspace-invalid"] = "This folder cannot be used.",
        ["problem.workspace-not-ascii"] =
            "Use a path with Latin letters only: Unity breaks on other characters (for example, a Cyrillic folder name). " +
            "Something like D:\\LCQuest works.",
        ["problem.workspace-too-long"] =
            "This path is too long: Windows build tools break on long paths. Keep it short, like D:\\LCQuest.",
        ["problem.workspace-in-game"] =
            "The working folder cannot be inside the game's folder. Pick another place, like D:\\LCQuest.",
        ["problem.workspace-program-files"] = "Windows protects Program Files. Pick another place, like D:\\LCQuest.",


        ["headset.title"] = "Headset",
        ["headset.quest"] = "Meta Quest 2 / 3 / 3S",
        ["headset.pico"] = "Pico 4 / 4 Ultra",
        ["headset.picoAbout"] =
            "The Quest build, converted for Pico by ovrport (a free tool, GPL license). Tested on Pico 4. On the first " +
            "start the game shows \"Preparing graphics\" for about a minute while things appear one by one: Pico 4 " +
            "hangs otherwise.",
        ["build.title"] = "Build",
        ["build.about"] =
            "The first build takes 1–1.5 hours on a fast computer and 3–5 hours on a slower one, plus downloads: " +
            "Unity compiles the game's shaders and data once. Later builds reuse that and take 20 minutes to an hour. " +
            "You can use the computer meanwhile.",
        ["build.lastApk"] = "Last APK: {0}",
        ["build.running"] = "Building… {0}",
        ["build.stopping"] = "Stopping…",

        ["step.unity-setup.title"] = "Unity",
        ["step.unity-setup.about"] = "The engine that builds the Quest version. Installed once, about 15 GB.",
        ["step.setup.title"] = "Build tools",
        ["step.setup.about"] = "Python and helper scripts, kept inside the working folder.",
        ["step.export.title"] = "Game files",
        ["step.export.about"] =
            "Copies the game's assets from your copy into a Unity project. Runs again only after game updates.",
        ["step.bake.title"] = "VR mod",
        ["step.bake.about"] = "Builds the LCVR VR mod into the game's code.",
        ["step.project.title"] = "Quest project",
        ["step.project.about"] = "Adapts the project for the headset: graphics, controls, VR.",
        ["step.unity.title"] = "APK",
        ["step.unity.about"] = "Unity imports everything and builds the game for Quest. The longest step.",

        ["step.pico.title"] = "Pico version",
        ["step.pico.about"] = "ovrport converts the APK for Pico: its VR runtime and controllers. A few minutes.",
        ["stage.export.download"] = "Downloading AssetRipper",
        ["stage.export.load"] = "Reading the game's files",
        ["stage.export.export"] = "Exporting assets",
        ["stage.bake.download"] = "Downloading LCVR and libraries",
        ["stage.bake.bake"] = "Building the mod into the game",
        ["stage.project.download"] = "Downloading files",
        ["stage.project.project"] = "Preparing",
        ["stage.project.done"] = "Finishing",
        ["stage.unity.import"] = "Importing assets",
        ["stage.unity.scripts"] = "Compiling scripts",
        ["stage.unity.scenes"] = "Building levels",
        ["stage.unity.shaders"] = "Compiling shaders",
        ["stage.unity.il2cpp"] = "Compiling the game's code",
        ["stage.unity.gradle"] = "Packing the APK",
        ["stage.pico.download"] = "Downloading Java and ovrport",
        ["stage.pico.patch"] = "Converting the APK for Pico",
        ["stage.unity-setup.cli-download"] = "Downloading Unity's installer",
        ["stage.unity-setup.editor"] = "Downloading Unity",
        ["stage.unity-setup.editor-install"] = "Installing Unity",

        ["status.Pending"] = "Waiting",
        ["status.Running"] = "Running…",
        ["status.Done"] = "Done",
        ["status.UpToDate"] = "Up to date",
        ["status.Failed"] = "Failed",
        ["status.Cancelled"] = "Cancelled",

        ["button.build"] = "Build APK",
        ["button.cancelBuild"] = "Cancel",
        ["button.install"] = "Install on the headset",
        ["button.openApkFolder"] = "Open APK folder",
        ["button.report"] = "Create report",
        ["button.checkUpdates"] = "Check for updates",
        ["button.uninstall"] = "Uninstall…",

        ["success.title"] = "The APK is ready!",
        ["success.noShare"] = "Do not share this APK: it contains the game's files. Every player builds their own.",

        ["log.title"] = "Log",
        ["log.debug"] = "Show everything (for troubleshooting)",
        ["game.notFoundMac"] =
            "Not found. Lethal Company has no Mac version on Steam: download the Windows version with SteamCMD, or choose a folder with Lethal Company.exe.",
        ["game.steamcmd"] =
            "Download with SteamCMD…",
        ["steamcmd.title"] =
            "Download Lethal Company with SteamCMD",
        ["steamcmd.text"] =
            "Lethal Company has no Mac version on Steam. SteamCMD, Valve's official command-line Steam client, downloads the Windows version for your account into the working folder. The builder needs only its files; it does not run it.",
        ["steamcmd.privacy"] =
            "Your password and Steam Guard code go to SteamCMD and from it only to Steam; the builder does not store them. SteamCMD remembers the login, so updating the game later asks for nothing.",
        ["steamcmd.user"] =
            "Steam account name",
        ["steamcmd.size"] =
            "About 1 GB is downloaded. The first start of SteamCMD also downloads its own update.",
        ["steamcmd.start"] =
            "Download",
        ["steamcmd.password"] =
            "Password",
        ["steamcmd.passwordTitle"] =
            "Steam password for {0}",
        ["steamcmd.passwordText"] =
            "SteamCMD has no saved login for this account yet. Enter the account's Steam password.",
        ["steamcmd.guardTitle"] =
            "Steam Guard",
        ["steamcmd.guardEmail"] =
            "Steam sent a code to the account's e-mail. Enter it here.",
        ["steamcmd.guardApp"] =
            "Enter the code from the Steam Mobile app (Steam Guard).",
        ["steamcmd.guardWrong"] =
            "That code did not work. Try the newest one.",
        ["steamcmd.preparing"] =
            "Preparing SteamCMD…",
        ["steamcmd.login"] =
            "Logging in to Steam…",
        ["steamcmd.login-confirm"] =
            "Approve the login in the Steam Mobile app on your phone…",
        ["steamcmd.download"] =
            "Downloading the game… {0}%",
        ["steamcmd.verify"] =
            "Checking the game's files… {0}%",
        ["err.steamcmd-signature"] =
            "SteamCMD is not signed by Valve, so it was not started. Delete the steamcmd folder in the working folder's tools and try again.",
        ["err.rosetta-missing"] =
            "SteamCMD is an Intel program and needs Rosetta. Open Terminal, run: softwareupdate --install-rosetta --agree-to-license, then try again.",
        ["err.steam-password"] =
            "Steam did not accept the account name or password.",
        ["err.steam-rate-limit"] =
            "Steam blocked logins for a while after several attempts. Wait about an hour and try again.",
        ["err.steam-not-owned"] =
            "This Steam account does not own Lethal Company",
        ["err.steamcmd-failed"] =
            "SteamCMD could not download the game. The details below show its last message.",
        ["more.title"] = "More VR ports by Dobutsu",
        ["more.text"] =
            "R.E.P.O. VR is out, and PEAK VR is coming soon. Dobutsu VR Installer shows our ports, finds your games in Steam and keeps every builder up to date.",
        ["more.button"] = "Get the installer",

        ["log.copy"] = "Copy all",

        ["update.title"] = "Updates",
        ["update.latest"] = "You have the latest version.",
        ["update.notConfigured"] = "This copy of the builder does not check for updates.",

        ["consent.title"] = "Before the first build",
        ["consent.intro"] =
            "To build the game, the builder downloads and installs these programs. All of them are free; each comes " +
            "with its own license.",
        ["consent.download"] = "Download: about {0}",
        ["consent.unity-cli.title"] = "Unity CLI {0}",
        ["consent.unity-cli.about"] = "Unity's own command-line installer. It installs Unity and its Android tools.",
        ["consent.unity-editor.title"] = "Unity {0} with Android Build Support (SDK, NDK, OpenJDK)",
        ["consent.unity-editor.about"] = "The engine that builds the game for Quest. About 15 GB on disk.",
        ["consent.android.title"] = "Android SDK and NDK",
        ["consent.android.about"] = "Google's tools for making Android apps. Unity's installer adds them.",
        ["consent.assetripper.title"] = "AssetRipper {0}",
        ["consent.assetripper.about"] = "Turns the game's files into a Unity project. GPL license.",
        ["consent.python.title"] = "Python {0} with packages",
        ["consent.python.about"] = "Runs the build scripts. Installed only inside the working folder.",
        ["consent.java.title"] = "Java {0} (Eclipse Temurin)",
        ["consent.java.about"] = "Runs ovrport. Only inside the working folder. GPL license with the Classpath Exception.",
        ["consent.ovrport.title"] = "ovrport {0}",
        ["consent.ovrport.about"] = "Converts the Quest APK for Pico. GPL license.",
        ["consent.long-paths.title"] = "Long file paths in Windows",
        ["consent.long-paths.about"] =
            "A system setting the build needs. Windows will ask for administrator rights.",
        ["consent.signIn"] =
            "One step is up to you: signing in with a free Unity account in your browser. The builder shows you how " +
            "when it gets there.",
        ["consent.agree"] = "I accept these licenses",
        ["consent.accept"] = "Accept",

        ["remove.title"] = "Uninstall",
        ["remove.intro"] = "Choose what to remove. Your saves are copied to the computer before anything is deleted.",
        ["remove.headset.title"] = "The game on the headset",
        ["remove.headset.about"] =
            "Needs the headset connected by cable. Your saves and settings are copied to the desktop " +
            "first (the folder \"LC Quest saves\").",
        ["remove.workspace.title"] = "The builder's files in {0}",
        ["remove.workspace.about"] =
            "The game project, the APK, the downloaded tools (AssetRipper, Python) and the logs. Copies of headset " +
            "saves in its backups folder stay.",
        ["remove.defender.title"] = "The Windows Defender exclusion",
        ["remove.defender.about"] = "{0} is scanned again. Windows will ask for administrator rights.",
        ["remove.unity"] =
            "Unity {0} was installed by Unity's own installer. If you do not use Unity for anything " +
            "else, remove them in Windows Settings → Apps → Installed apps.",
        ["remove.unity.open"] = "Open Installed apps",
        ["remove.exe"] = "The builder cannot delete itself: delete LCQuestBuilder.exe and its folder afterwards.",
        ["remove.button"] = "Remove",
        ["remove.uninstall"] = "Removing the game from the headset…",
        ["remove.removing"] = "Removing the builder's files…",
        ["remove.done.title"] = "Removed",
        ["remove.done.headset"] = "The game is removed from the headset. It had no saves.",
        ["remove.done.headsetSaves"] = "The game is removed from the headset. Your saves are in {0}.",
        ["remove.done.workspace"] = "The builder's files are deleted.",
        ["remove.done.defender"] = "The Defender exclusion is removed.",
        ["remove.done.kept"] = "Kept: {0} (copies of headset saves). Delete it yourself if you do not need them.",
        ["remove.done.failed"] = "Could not remove:\n{0}",
        ["remove.done.exe"] = "The builder closes now. Delete LCQuestBuilder.exe and its folder to finish.",

        ["defender.title"] = "Build faster",
        ["defender.text"] =
            "Windows Defender checks every file the build writes, and a build writes tens of thousands. Excluding the " +
            "working folder {0} from scanning usually makes builds faster. The folder holds only the game project and " +
            "the tools the builder downloaded and checked. Windows will ask for administrator rights.",
        ["defender.undo"] =
            "You can undo it in Windows Security → Virus & threat protection → Manage settings → Exclusions. The " +
            "builder asks only once.",
        ["defender.yes"] = "Exclude the folder",
        ["defender.no"] = "No, thanks",

        ["notice.title"] = "Playing with friends",
        ["notice.offline"] =
            "The headset has no Steam, so the game runs in LAN mode there. Friends on PC host in LAN mode and you " +
            "join by their IP; or they host the usual Online game and you join through the Steam bridge, a small " +
            "program on your own Windows PC with Steam (LCQuestSteamBridge.exe, on the same release page).",
        ["notice.risk"] =
            "Everyone needs the same game version. No mods are needed on the PCs.",
        ["notice.privacy"] = "The builder sends nothing anywhere.",
        ["notice.ok"] = "Understood",

        ["license.title"] = "Unity needs a free license",
        ["license.failed"] = "Unity refused to run without a license.",
        ["license.intro"] =
            "Unity is free, but it runs only after you sign in with a Unity account. It takes a couple of minutes:",
        ["license.step1"] = "Press \"Sign in to Unity\": Unity's sign-in page opens in your browser.",
        ["license.step2"] = "Sign in, or create a free Unity account.",
        ["license.step3"] = "Come back here and press \"Check again\". The builder adds the free Unity Personal license.",
        ["license.terms"] =
            "Unity Personal is free for individuals and small companies; adding it means you accept Unity's terms.",
        ["license.termsLink"] = "Unity's terms",
        ["license.signIn"] = "Sign in to Unity",
        ["license.checkAgain"] = "Check again",

        ["untested.title"] = "Untested game version",
        ["untested.text"] =
            "Your game version ({0}) has not been tested with this builder. The build may fail, or the game may " +
            "misbehave in the headset. A builder update usually adds support soon: check for updates first.",
        ["untested.build"] = "Build anyway",

        ["cancel.title"] = "Stop the build?",
        ["cancel.text"] = "Finished steps are kept: the next build continues from where this one stopped.",
        ["cancel.stop"] = "Stop",
        ["cancel.continue"] = "Keep building",

        ["close.title"] = "Close the builder?",
        ["close.text"] =
            "The builder is still working. Closing the window stops it; finished build steps are kept.",
        ["close.stop"] = "Stop and close",
        ["close.keep"] = "Don't close",

        ["error.title"] = "Something went wrong",
        ["error.reportHint"] = "If you ask for help, attach a report: it holds only logs, no game files.",
        ["error.report"] = "Create report",
        ["error.installInHub"] = "Install in Unity Hub",
        ["error.installInHubHint"] =
            "Unity Hub opens its install window for the right Unity version. Tick \"Android Build Support\" together " +
            "with \"OpenJDK\" and \"Android SDK & NDK Tools\", install, then press \"Build APK\" again. No Unity Hub " +
            "yet? Download it from unity.com first.",
        ["error.downloadHub"] = "Download Unity Hub",
        ["error.unexpected"] = "An unexpected error: {0}",

        ["err.download"] =
            "A download failed. Check your internet connection and try again: the build continues where it stopped. If it " +
            "fails again, your network may block the server: turn on a VPN, or download the file yourself as shown below.",
        ["err.download-hash"] =
            "A downloaded file is damaged (its checksum does not match). Try again; if it happens again, create a report.",
        ["err.assetripper-start"] =
            "AssetRipper, the program that reads the game's files, did not start. An antivirus may be blocking it: try " +
            "again, or add the working folder to the antivirus exceptions.",
        ["err.assetripper"] =
            "AssetRipper stopped before it finished reading the game's files. Try again; if it happens again, create a report.",
        ["err.export-empty"] =
            "The game's files could not be extracted. Verify the game in Steam (Properties → Installed Files → Verify " +
            "integrity of game files) and try again.",
        ["err.bake-failed"] =
            "This version of the game is not supported yet: the VR mod does not fit it. Wait for a builder update " +
            "(the builder checks for updates when it starts).",
        ["err.bake-tool"] =
            "The builder could not build the VR mod into the game on this computer — it is not your game's version. " +
            "Please create a report and send it to us.",
        ["err.unity-missing"] =
            "Unity is not installed. Install Unity 2022.3.62f3 with Android Build Support (SDK, NDK and OpenJDK) in " +
            "Unity Hub, then build again.",
        ["err.unity-license"] =
            "Unity refused to work without a license. Build again and sign in to Unity when the builder asks: it adds " +
            "the free Personal license.",
        ["err.disk-full"] =
            "The disk is full. Free up space (the first build needs about 40 GB) and build again: it continues where it stopped.",
        ["err.disk-space"] =
            "Not enough space in the working folder: the first build needs about 40 GB, later ones about 6 GB. Free up " +
            "space or choose a working folder on another disk.",
        ["err.disk-space-unity"] =
            "There is not enough space for Unity (about 20 GB) on the system disk or on the working folder's disk. " +
            "Free up space and try again.",
        ["err.unity-android"] =
            "Unity is missing its Android modules. In Unity Hub open Installs → Unity 2022.3.62f3 → Add modules and add " +
            "Android Build Support with OpenJDK and Android SDK & NDK Tools.",
        ["err.unity-compile"] =
            "The project's code did not compile. That is the builder's fault, not yours: create a report and send it to us.",
        ["err.unity-failed"] =
            "Unity could not build the APK. Try again; if it happens again, create a report and send it to us.",
        ["err.unity-install-failed"] =
            "Unity's installer could not install Unity by itself. Install it from Unity Hub's own window: use the " +
            "button below.",
        ["err.unity-cli-missing"] = "This builder's kit has no Unity installer. Download the builder again.",
        ["err.quest-unauthorized"] =
            "The headset has not allowed USB debugging yet. Put it on, accept the prompt (tick \"Always allow from this " +
            "computer\") and try again.",
        ["err.quest-offline"] = "The headset is not responding. Reconnect the cable, wake the headset up and try again.",
        ["err.quest-storage"] =
            "Not enough space on the headset: the game needs about 4 GB. Delete something from the headset and try again.",
        ["err.quest-install"] =
            "Installing on the headset failed. Reconnect the headset and try again; the headset's answer is in the details.",
        ["err.quest-backup"] =
            "Your saves could not be copied from the headset, so nothing was changed on it. Reconnect the headset and " +
            "try again.",
        ["err.quest-restore"] =
            "The game is installed, but your saves could not be put back. They are safe on this computer, in the " +
            "working folder (backups); try installing again.",
        ["err.adb-missing"] =
            "The program that installs games on the headset (adb) comes with Unity, which is not installed yet. Build " +
            "the APK first, or install it with SideQuest or Meta Quest Developer Hub.",
        ["err.pico-convert"] =
            "Converting the APK for Pico failed. The details and logs\\ovrport.log in the working folder say why; " +
            "\"Create report\" collects them.",
        ["err.update-signature"] = "The update is not signed by the builder's authors, so it was not installed.",
        ["err.update-offline"] = "Could not check for updates. Check your internet connection.",
        ["err.game-missing"] = "The game was not found. Choose the game's folder (the one with Lethal Company.exe).",

        ["install.searching"] = "Looking for the headset…",
        ["install.stop"] = "Closing the game on the headset…",
        ["install.install"] = "Installing on the headset (a minute or two)…",
        ["install.backup"] = "Copying your saves from the headset…",
        ["install.uninstall"] = "Removing the old version…",
        ["install.restore"] = "Putting your saves back…",
        ["install.done.title"] = "Installed on the headset",
        ["install.done.text"] =
            "Find the game on the headset in Library → Unknown Sources (the filter at the top right).",
        ["install.done.reinstalled"] =
            "The old copy was signed by another computer, so it could not be updated in place: the game was " +
            "reinstalled, and your saves and settings were copied back.",
        ["install.none.title"] = "Headset not found",
        ["install.none.intro"] = "Connect the headset to this computer:",
        ["install.none.step1"] =
            "Turn on Developer Mode for the headset in the Meta Horizon app on your phone (headset settings → " +
            "Developer Mode).",
        ["install.none.step1Pico"] =
            "Turn on developer mode on the Pico: Settings → General → About, tap \"Software version\" 7 times; " +
            "then Settings → Developer → USB debugging.",
        ["install.none.step2"] = "Connect it with a USB-C cable that carries data (some cables only charge).",
        ["install.none.step3"] = "Put the headset on and allow USB debugging.",
        ["install.none.drivers"] = "On Windows, also install Meta's \"Oculus ADB Drivers\":",
        ["install.none.alternative"] =
            "You can also install the APK yourself with SideQuest or Meta Quest Developer Hub.",
        ["install.none.alternativePico"] = "You can also install the APK yourself with adb or SideQuest.",
        ["install.unauthorized.title"] = "Allow USB debugging",
        ["install.unauthorized.text"] =
            "The headset is connected but does not trust this computer yet. Put it on and accept \"Allow USB " +
            "debugging?\" (tick \"Always allow from this computer\").",
        ["install.pick.title"] = "Choose the headset",
        ["install.pick.text"] = "Several devices are connected. Which one gets the game?",
        ["install.pick.button"] = "Install",
        ["install.deviceUnknown"] = "Android device",
    };
}
