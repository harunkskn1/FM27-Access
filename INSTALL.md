# Installing and managing FM27 Access

Use FM27Access-Installer.exe to install, update, repair or remove the mod. You
need Windows 10 or 11 x64, Football Manager 2027, a screen reader and Microsoft
Edge WebView2. The package includes .NET and BepInEx.

[Download Installer 1.0.5](https://github.com/harunkskn1/FM27-Access/releases/latest/download/FM27Access-Installer.exe) once to switch to this project's update channel.
The [release page](https://github.com/harunkskn1/FM27-Access/releases/tag/v0.2.2)
also provides the complete ZIP, its manifest and the standalone HTML manual.

For the Steam/Xbox compatibility correction, use installer engine **1.0.4** or
newer and update the mod to **0.2.0**. Updating only the installer does not replace
0.1.0's compatibility contract. The installer selects `winhttp.dll` for Xbox/
Microsoft Store and `version.dll` for other stores, using the same pinned bytes.
It migrates only an unchanged receipt-owned alternative, preserves shared or
modified files and rolls back interrupted operations. Never install both proxies.

## Install with the universal installer

Open the installer, select a
language, a detected installation (or browse to its `fm.exe` folder), and an
official stable mod version. The primary action becomes Install, Update, Repair
or Downgrade according to the installed version. Older versions require an
explicit confirmation. Repair uses the installed version's own official package.
Use Check for updates to refresh the catalog; offline results are marked as cached.
Use Tab to reach Installer messages and reread any progress, warning or error.
A standard Windows dialog confirms completion; press OK to return to the installer.
Opening the installer does not trigger an automatic status announcement. Use
the standard Windows controls to explore the installation and version information.
Installer engine 1.0.2 checks for its own updates at startup and asks before
downloading/restarting; the current engine version is shown in the title.
The installed mod version has a single primary Repair action.

For Xbox/Microsoft Store, the actual destination is **Content**, containing
`fm.exe`, for example `C:\XboxGames\Football Manager 27\Content`. If a parent
folder is selected, the installer can resolve its Content child; it still
installs inside Content. Never extract beside Content or into XboxGames itself.
Steam is the tested primary target. The Xbox compatibility correction is checked
against preserved actual 0.9.2435.0 compiler/API inputs, but a fresh Xbox/Microsoft
Store launch and Epic still need live validation. Store detection is not a
coverage claim.

For a downloaded package, keep the versioned ZIP and `FM27Access-Manifest.json`
together and choose **Install ZIP**, then select the manifest. This offline path
uses the same integrity, compatibility, collision and receipt checks. For direct
manual copying, extract the ZIP outside the game and inspect its manifest. Its
canonical proxy is `version.dll`; Xbox/Microsoft Store requires that file named
`winhttp.dll` instead. Compare every existing destination before merging and
never keep both names or overwrite unknown loader/mod files. Direct copies are
unmanaged and cannot be removed by the
manager without an installation receipt. Prefer the receipt-managed offline path.

Updates preserve player settings, bookmarks and saves. Uninstall removes only
unchanged receipt-owned mod files and keeps the shared BepInEx loader, other mods
and personal data. Interrupted operations expose Recover; modified files block
unsafe removal. Logging has its own restoration receipt. The production loader
configuration disables its console before launch and keeps only
Fatal/Error/Warning disk logs; no log window opens with the game or Companion.
The manual ZIP includes the same console-off defaults for a fresh installation.

The first normal game launch may take time and have no speech while BepInEx
prepares the game integration locally. The mod checks compatibility before
starting; keep files generated for each installation in that installation. User Guide
opens the selected language, updates from the canonical source when reachable,
and falls back to the bundled/cached guide offline. Update installer updates
the manager separately from the mod. Error details are available in the actual
error dialog rather than as an inert main-screen button.

Existing developer deployments keep their original receipts. Their files are
recognized but never silently adopted or overwritten by the new manager. Remove
the old deployment using its original developer uninstaller, with the game closed,
before installing through the universal installer. See the developer reference below
for those separate installation receipts.


Developers building from source can use the [separate deployment reference](docs/DEVELOPER_INSTALLATION.md).
