# Distribution, selected builds and publication

## Independent Steam releases

This continuation publishes to `harunkskn1/FM27-Access`. The public CI validates
portable components. The full distribution uses a clean local checkout and the
verified licensed Steam installation. Upstream hosted release jobs are scoped
to their original repository.

```powershell
./scripts/package-distribution.ps1 -GamePath '<Steam game root>' -OutputPath artifacts/distribution-candidate -BuildInstaller
```

Use `-BuildInstaller` for the first release or an intentional engine rebuild.
Later, the same packager can reuse the matching installer from this
repository's stable releases. The first release requires the new Installer
1.0.5 executable so the installer can discover this repository's catalog.
Packaging verifies the exact native reference pin, loader archive, binaries,
manifest, source archive and checksums. Upload the eight verified assets to a
draft on the exact printed commit. Verify the uploaded checksums and asset
names before publishing the draft. Publish only after the maintainer requests
that version.

The sections below are the upstream distribution history and workflow reference.

## Authorized 0.2.0 preparation — F214

The maintainer authorizes0.2.0 with the six verified local source commits after
55d6082, private compiler-input refresh and the existing trusted-main publication
workflow. Private main/ZIP/pin is03eba84ebe1db8fe2a1d2f7358ae77b6a3e479f6,
Steam26620374 reference identityA69907E2956FEB792E64D5C9940D1099B11AC350E5139E117DD5C106F6635FFC.
The universal engine remains1.0.4; package-distribution reuses the exact existing
official installer binary. Release notes/changelog describe player behavior,
while hashes, compiler/native details and test counts remain in these records.
Existing0.1.0/0.1.1 releases and tags remain unchanged. Successful hosted build,
exact-asset native qualification, protected approval, publication and installer
catalog discovery are recorded when complete; preparation is not publication proof.

## Published 0.1.1 / installer1.0.4

[v0.1.1](https://github.com/leoguimaoficial/Football-Manager-2027-Access/releases/tag/v0.1.1)
uses exact source22dfbddd6f1c54433c8e513a709fae2c33c8fbf1 and successful trusted
main build43772243508. Approved publication43773043909 uploaded the eight original
assets without rebuilding. Every public download passes full verification and
matches the selected hosted bytes. v0.1.0/tag2a6773ce and all of its asset IDs and
digests remain unchanged. Private compiler ZIP/main/pin is88df2f483130877ca7efc0d8c5e2c5edee945aad.

The actual bundled engine1.0.4 transaction installs259 exact files on Steam and
its hosted API contract accepts both actual Steam and preserved Xbox references.
Final cold Steam startup and scoped native men's-table regressions pass; fresh
Xbox live qualification remains pending and is stated in the public notes. The
installer embeds the exact complete959866-byte guide (SHA256599BE86F17B9C92CD32A5CFC26B1F4FE1BFE4BE2465FD7391CC6A8EE82BE83EF).
Actual public1.0.3 Core discovers engine1.0.4/mod0.1.1 and requires engine update
for the new manifest; current1.0.4 offers no engine update. Both fetch the same
complete canonical guide. The new tag identifies built source, while subsequent
evidence-only commits do not rebuild or replace the release.

Post-publication recognized-output cleanup removed21 generated outputs/1.76GiB.
The compact current-verification record and receipts remain. Two old private
copies previously blocked from deletion remain266MiB; the new authorized private
refresh work used artifacts and was removed normally. Installed game and saves
were preserved.

## Authorized 0.1.1 / installer1.0.4 preparation

The maintainer explicitly authorizes integrating the measured table improvements,
correcting Xbox/Microsoft Store coexistence, updating the private compiler ZIP and
publishing a new0.1.1 release with engine1.0.4. Original0.1.0 assets/tag remain
intact. The new package/profile declares `by-store`, requires engine1.0.4 and
contains only canonical version.dll. Installer and runtime guard resolve Xbox to
winhttp.dll and other stores to version.dll without shipping/installing two proxies
or changing bytes; exact installed paths/hashes remain receipt-owned.

The Xbox API refusal is separately fixed in the required-member capture, not by
removing the compatibility guard. Actual real-reference compilation/API checks
cover Steam and preserved Xbox0.9.2435.0; fresh Xbox live qualification is pending.
Private build-reference ZIP is explicitly refreshed at88df2f483130877ca7efc0d8c5e2c5edee945aad
with identity1650B2B6032CAA78EE772DFFB9F3F4A8F556D22775FBD9F342BD9DF2C8DB5C0B.
Temporary refresh work now uses ignored artifacts, covered by the existing cleanup
routine. The two previously blocked old private copies are not deleted indirectly.

Local regression and complete twenty-language guide checks pass as recorded in
testing. Exact hosted build, cold Steam installation and public-download evidence
will be recorded on completion; prepared source is not publication proof.

FM27 Access 0.1.0 is the first public release, explicitly authorized by the
maintainer on 2026-11-15. GitHub-hosted Windows runners build and verify the full
distribution. Publication promotes the selected original artifacts after
approval. The existing [known issues](KNOWN_ISSUES.md) and recorded qualification
limits remain in force. Local packaging never creates a release or tag.

The [published 0.1.0 release](https://github.com/leoguimaoficial/Football-Manager-2027-Access/releases/tag/v0.1.0)
has its mod payload from source commit `2a6773ce2dbb2e1434f5dca3b897ae36720db0c5` and successful
[hosted build 43745356921](https://github.com/leoguimaoficial/Football-Manager-2027-Access/actions/runs/43745356921).
The maintainer explicitly authorized this one-time same-version replacement for
Steam. The existing release ID and `v0.1.0` tag were retained; the tag now points
to that selected source. No additional release/version was created. Old assets
were backed up and retained until all replacement downloads were verified.
At that Steam refresh, all eight public downloads were fetched without authentication and compared with
the original artifact; sizes, hashes, source provenance and the public tag match.
The actual installer service finds one stable version, 0.1.0, validates its
260-file manifest and retrieves the online guide. This mod build included installer
engine 1.0.1; the manifest still requires 1.0.1 for owned proxy migration. Player ZIP SHA-256:
`C3E708F96E458721427904ED41666CBCBA94CC68BE54197BD1660DE4EB28729C`.
That exact hosted/public payload cold-started on Steam as core `12107ea9` and
passed the four-audit native main-menu action/focus suite before publication.

### Complete twenty-language manual and installer 1.0.3

The maintainer clarified that every language must receive the complete same
manual. Installer1.0.3 is the unchanged original artifact from successful
[hosted run43753402566](https://github.com/leoguimaoficial/Football-Manager-2027-Access/actions/runs/43753402566)
at `fda06fb4f122b88b5063deaf43d5f17b3cc38630`. The complete HTML matches that source
and successful
[documentation run43753402513](https://github.com/leoguimaoficial/Football-Manager-2027-Access/actions/runs/43753402513).
All twenty editions now retain14 sections,257 content units and the same eight
reference targets. Their revision stamps and structural contract prevent a
shortened or stale edition from building. See the editorial evidence notes for
translation assistance and the remaining native-speaker review distinction.

The exact full HTML bytes were verified inside the original hosted single-file
installer, so its offline copy matches the complete standalone manual. Installer
SHA-256: `26784C310580E841E7F7CBFD4BE6ACBDA9D7A065204D5C49AB9711B9169CBB73`.
Manual SHA-256: `F6231B801D718929DF0B7990F29F6CDDBF26E15FF1858AEABC0666BD78EE0AF2`.
Only installer EXE/metadata, manual and checksums changed. All eight public
downloads pass full verification, with original mod/source ZIPs, manifest,
build-info IDs/hashes and tag2a6773ce retained. Release ID446195775 is unchanged.
The original1.0.1 Core finds exact public1.0.3 and retrieves the complete current
manual;1.0.3 finds no newer engine and retrieves the same manual. This follow-up
does not repeat or claim an original-user GUI update or a game reinstall.

### Earlier independent installer 1.0.2 and manual refresh

The maintainer subsequently requested an installer-only update and a fuller
beginner manual. The installer comes unchanged from successful
[hosted run 43751083467](https://github.com/leoguimaoficial/Football-Manager-2027-Access/actions/runs/43751083467),
source `d7d2e9a65ae9c1570dc8a32fd7ed7387955a1170`. The manual is byte-identical to
that source and the separate successful
[documentation run 43751083600](https://github.com/leoguimaoficial/Football-Manager-2027-Access/actions/runs/43751083600).
Only the installer EXE, its metadata, the separately requested manual and the
checksum file were replaced. All eight resulting public assets were downloaded
without authentication and fully verified. The four mod/source/manifest/build-info
assets retain their IDs and exact hashes; `v0.1.0` still points to `2a6773ce`.
The existing release ID446195775 remains; no new tag or release was created.

Installer SHA-256: `D51D0DD86746D7BDF6A82E95740B3BD9DC574B07978990021B26523FCDE38BB9`.
Manual SHA-256: `8E729F2E7B3530F383749E1B14F9C4202E796B2789A2AD59560D2F54FC892DA6`.
Schema-1 installer metadata carries independent source/build provenance; the
historical mod build-info, minimum engine 1.0.1 and mod source ZIP stay unchanged.
The corresponding 1.0.2 installer source is publicly available at the selected
repository commit, linked from the release. Old engines accept the extra metadata.

The exact original public 1.0.1 Core source was compiled into an isolated
qualification host. Against the real public release it finds 1.0.2, verifies the
download and invokes the production helper. Parent exit, atomic replacement,
exact previous backup, receipt, official 1.0.2 restart and helper cleanup pass.
This qualifies the update engine, not automation of the original user's Yes/No
dialog. Their Downloads installer remains unchanged at 1.0.1 for a personal test.
That old UI requires **Update installer**; automatic startup prompts begin in
1.0.2. The new engine's public service reports no newer update and retrieves the
exact canonical manual. Actual game receipt and installed Host hashes are unchanged.

The original (superseded) assets used commit
`6ed06c8b58c5a515b9d46c4fbb30a8cb3c051faa`,
[build 43735160905](https://github.com/leoguimaoficial/Football-Manager-2027-Access/actions/runs/43735160905)
and [publication 43735594264](https://github.com/leoguimaoficial/Football-Manager-2027-Access/actions/runs/43735594264).
The normal release workflow still refuses tag reuse; the explicit one-time
maintenance replacement does not authorize automatic future overwrites.

## Build a complete candidate

```powershell
./scripts/package-distribution.ps1 -GamePath '<qualified local game root>' `
  -OutputPath artifacts/distribution-candidate
```

The command requires a compatible local game, the exact pinned loader and fresh
locally generated interop. Generated compiler references are also retained in an
explicitly authorized private repository for hosted builds; they never enter
public Git, source archives or player downloads. The five-project solution builds in Release with tools
disabled, and the existing binary inspector verifies production behavior. The
Companion is an embedded-resource C#/WebView2 app; there is no npm build to invent.
Its existing JavaScript tests remain separate from native game qualification.

The new package includes pristine redistributable BepInEx downloaded from its
locked origin/hash, never a copy of a developer's installed game directory.
The only source binary exception remains the exact licensed Prism dependency.
Licenses for the loader, its .NET runtime, the Companion runtime, Prism, WebView2
and other retained dependencies accompany the mod payload.

Assets are:

| Asset | Purpose |
| --- | --- |
| `FM27Access-Installer.exe` | Universal independent installer engine |
| `FM27Access-Installer.json` | Engine version, SHA-256, size and official asset URL |
| `FM27Access-vVERSION.zip` | Full manual payload including pinned loader and console-off defaults |
| `FM27Access-Manifest.json` | Versioned schema, package and per-file integrity/ownership contract |
| `FM27Access-vVERSION-source.zip` | Corresponding source and licensed Prism exception |
| `FM27Access-UserGuide.html` | Standalone offline multilingual guide |
| `build-info.json` | Run ID, source and private-input commits, reference identity, versions and production flags |
| `SHA256SUMS.txt` | Exact list of assets and checksums |

Local dirty builds are explicitly marked and cannot be promoted by the release
verifier. Official runs require a clean checkout and bind artifacts to both run
ID and commit SHA. No game fingerprints, local paths, install receipts, logs,
settings, saves, generated interop or proprietary game files enter source ZIPs.
The deployment profile retains the native hash/API evidence needed by the guard;
it contains no game binary.

## Automatic hosted builds

1. Push the reviewed source/workflows. Hosted Windows CI validates pull requests
   and `main`: game-independent tests, production profile, installer tests,
   Companion tests, multilingual guide/browser/axe checks and self-contained builds.
2. Trusted `main` builds read the exact private commit pinned in
   `packaging/build-references.json`, using the Actions secret
   `FM27_BUILD_REFERENCES_SSH_KEY`. This is a read-only deploy key restricted to
   `leoguimaoficial/FM27Access-Build-References`; no personal GitHub token is
   stored in the workflow. Pull requests and development branches cannot access
   this input through the distribution job.
3. The runner verifies the archive checksum, allowed paths, managed PE metadata,
   every DLL hash and public reference identity. It downloads the official loader
   from `packaging/loader.lock.json`, checks its hash, builds the mod and Companion
   and packages the universal installer. It needs no game installation,
   self-hosted runner or developer computer.
4. Create environment `fm27-release`, add required reviewer(s), disable
   administrator bypass and restrict deployments to `main`. The workflow checks
   required reviewers before it can reach publication. Verify bypass restrictions
   in GitHub settings; the consulted REST environment schema does not expose that
   switch, so the workflow does not pretend to validate it through a missing field.
5. Run the CI workflow on the exact intended `main` commit. Artifacts retain
   their run ID/SHA for 90 days, subject to repository retention limits.
   Preserve the GitHub Actions logs and qualification evidence before approval.

The private input, read-only secret and required-reviewer environment are
configured for this repository. New pushes to `main` automatically build full
distribution artifacts; building alone does not publish a version.
GitHub's [required reviewers documentation](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
describes the actual approval mechanism; no dynamic build picker is claimed.

## When Football Manager updates

BepInEx generates interop locally when a player starts the game. Those generated
DLLs are not shipped in the mod ZIP. The compiler also needs reference DLLs to
build the plugin, so GitHub reuses the pinned private copy between mod releases.

The normal developer build (`scripts/build.ps1 -GamePath ...`) checks the real
game fingerprints, current BepInEx generation state and reference hashes against
the cloud baseline. A change stops the build with this refresh command:

```powershell
./scripts/update-build-references.ps1 -GamePath '<updated game root>'
```

The maintainer can enable this refresh automatically inside the normal build:
`git config --local fm27.autoUpdateBuildReferences true`. The current maintainer
checkout keeps it disabled and uses an explicitly authorized refresh. Other contributors keep the validation-only default
and do not need private repository credentials for an unchanged baseline.

After BepInEx has regenerated current interop, the command exports only managed
references, confirms the repository is private, creates the checksum index,
commits and pushes the private bundle, then updates the public pin. It uses the
maintainer's existing Git Credential Manager authentication during a requested
build or explicit refresh. An unchanged identity needs no copy or upload. No background process or
scheduled task is installed. Test the game adaptation and commit the pin with it;
future hosted releases use that exact input automatically. GitHub cannot detect
an uninstalled game update or generate interop without the game. An API change
can require source adaptations and live regression; replacing compiler input
alone does not establish gameplay compatibility.

## Select and approve a release

Open **Publish selected verified build** on `main` and supply the successful CI
run ID, exact 40-character commit, version already built, channel and English
notes. The verifier checks the workflow identity, successful trusted main run,
nonexpired matching artifact, embedded run/commit/version and all hashes. It
refuses an existing tag or release. A prerelease version cannot be marked stable.

After validation, the publication job waits for `fm27-release` approval. It
downloads and verifies the **same original artifacts** again, creates the tag
at the selected SHA, creates a draft, uploads assets, then publishes. It never
rebuilds current main after approval. Incomplete upload leaves a draft for
inspection; it is not automatically published or silently overwritten on retry.
An expired artifact requires a new validated run at the original commit, as
described by [GitHub's artifact retention guidance](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/download-workflow-artifacts).

The first tag is `v0.1.0`, with title `FM27 Access v0.1.0`. Source updates keep
the mod version centralized in `Directory.Build.props` and record the release in
`CHANGELOG.md` when publication is authorized;
engine changes independently bump `installer/InstallerVersion.props`.

## Permanent links, engine updates and independent documentation

The permanent [installer download](https://github.com/leoguimaoficial/Football-Manager-2027-Access/releases/latest/download/FM27Access-Installer.exe)
follows the latest stable release. Every mod release must
attach the universal installer and engine metadata. Use the last validated
engine binary when its version has not changed; do not relabel the mod version
as an engine version.

An explicitly authorized installer-only update replaces just the executable,
`FM27Access-Installer.json` and their entries in `SHA256SUMS.txt`. Preserve the
mod ZIP, source ZIP, manifest, build-info, guide and mod tag byte for byte.
Select the exact successful hosted installer artifact; record its independent
`sourceCommit` and `buildRunId` in the schema-1 installer metadata. These optional
fields remain compatible with older engines. The public repository commit is
the corresponding installer source; the historical mod source ZIP remains
unchanged. Verify the full downloads with `verify-distribution.ps1`, supplying
`ExpectedInstallerVersion`, `ExpectedInstallerCommit` and `ExpectedInstallerRunId`
as well as the original mod identity. Keep the previous installer until public
download/hash checks pass. Never substitute a newly rebuilt mod distribution.

Release notes shown to players should explain what they can do and what changed
in ordinary language. Keep native runtime details, hashes, build IDs and test
counts in this document and the testing records. The installer renders release
Markdown as readable native text, not raw formatting punctuation.

The current request also authorizes a separately improved user manual. Its
generated standalone HTML can be refreshed alongside the installer; the
canonical manual on main is fetched by both old and new installers. This does
not replace the historical mod/source ZIPs, game manifest, build-info or tag.
Retain their exact original hashes and record the new manual's source separately.

The guide's maintained source is `docs/user/locales/`. Run
`node docs/user/build-guide.cjs` after editing it. The generated HTML contains
all languages, preserves section anchors during language changes, respects the
installer query/browser preference, and works locally without external assets.
The documentation workflow validates it independently of mod binaries. Merge
reviewed guide changes to `main` to update the canonical raw HTML consumed by
the installer; it downloads a newer copy and retains an offline cache.

This canonical-repository strategy works with both mutable and immutable
releases. Historical release HTML stays attached unchanged. It does not replace
protected assets: [GitHub immutable releases](https://docs.github.com/en/code-security/concepts/supply-chain-security/immutable-releases)
lock published assets and tags, while a separate canonical guide can evolve.

## Qualification before release

Release qualification is separate from the current package's local installation.
Run a clean-machine first installation and first-launch native generation,
update/downgrade/repair/removal/reinstall with real official assets, multiple
installations, game-running and permission cases, interruption/recovery,
WebView2 missing-runtime handling, and a real installer self-update/restart.
Qualify eligible Steam/Epic builds separately from discovery fixtures and Xbox
targeted evidence. Verify keyboard/focus, UI Automation names and state, progress
announcements, error-dialog details, language persistence, RTL, high contrast and
DPI. Manual NVDA testing remains outstanding and is not replaced by axe or unit
tests. Keep unresolved gameplay issues recorded rather than declaring release
readiness from a successful package build.
