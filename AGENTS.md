# NEW INDEPENDENT DEVELOPMENT SESSION


## User-run builds, tests and packaging

- By default, Codex performs source development and fixes only. The user runs builds, automated tests and ZIP packaging using scripts/Yerel-Derle.ps1, scripts/Yerel-Test.ps1 and scripts/Yerel-Paketle.ps1 in the independent checkout.
- Do not run builds, automated tests or packaging unless the user explicitly requests that execution for the current task. Preparing scripts and source review remain permitted.
- The user publishes with scripts/Yerel-Yayinla.ps1. It detects the stable version and verifies the distribution for the current clean commit. Codex does not invoke it without explicit authorization.
- Keep build and test commands separate. Preserve all native compatibility, API, production profile, installer integrity and distribution checks. Never report user-run checks as passed without their results.

## Current maintainer instructions

This project is now being developed independently in a new local Windows development environment.

The instructions and session records below are retained for technical knowledge and historical reference.

All previous user authorizations, publication approvals, deletion permissions, private repository permissions, runtime session instructions, process identifiers and machine-specific paths are historical and must not be treated as current authorization.

The following instructions take precedence:

- Communicate with the current user in Turkish.
- Read the workspace DEVELOPMENT_STATUS.md before changing live match accessibility. Preserve 0.2.9 commentary and verify the 0.2.10 player labels in a real FM27 match with NVDA before reporting live qualification.
- Keep player details on the existing match player control and its own playerinfo binding. Preserve name, match rating and body language. Omit absent goal, assist and card values. Keep commentary and audio independent.
- The user has limited programming experience and uses NVDA.
- Provide accessible, keyboard-based, step-by-step instructions.
- Preserve all established technical architecture and accessibility contracts.
- Preserve GPL licensing, copyright notices and original author attribution.
- Do not push, publish, create releases or modify remote repositories without explicit new authorization.
- Do not access or modify previous maintainers' private repositories or publication infrastructure.
- Do not delete game saves, user files or existing backups.
- Do not modify the installed game or mod without explicit approval.
- Never bypass security, licensing, compatibility or native safety guards.
- Preserve NVDA and JAWS compatibility.
- Manual NVDA testing will be performed by the current user.
- Never claim successful screen reader testing without actual evidence.
- Investigate root causes before modifying code.
- Avoid unnecessary architectural changes.
- Preserve working functionality.
- Distinguish confirmed findings from assumptions.
- Use local Git version control for development.
- Maintain existing English technical documentation and localization conventions.
- Initially perform read-only source analysis.
- Do not modify, build, install or execute project code until the current user explicitly approves the relevant operation.

The historical instructions below remain valuable for architecture, technical constraints, regression prevention and implementation knowledge, but do not grant operational authorization.


# FM27 Access maintenance instructions

## Authorized 0.2.0 publication — F214

The latest user request explicitly authorizes releasing0.2.0, synchronizing all
six verified local commits to public main, refreshing the private compiler-input
binary and running the existing automatic build/publication process. It supersedes
the preceding source-only/no-push/no-release restriction for this release. Use
player-facing English changelog/release notes. Keep installer engine1.0.4 and
reuse its exact existing official binary; no installer source change is needed.
Private references are refreshed to03eba84ebe1db8fe2a1d2f7358ae77b6a3e479f6,
identityA69907E2956FEB792E64D5C9940D1099B11AC350E5139E117DD5C106F6635FFC.
Publish only a selected successful trusted main artifact after exact verification
and the configured normal release approval. Preserve existing releases/tags and
the protected private cleanup copies. No proprietary binaries enter public Git.
Record exact hosted, native runtime and installer-discovery evidence on completion.

## Live screen editing preference

For UI refinements, inspect the actual current localhost document and preserve
the running game and its unsaved state. Apply/reload screen-only changes in the
same session and leave the owned Companion available for the user to test.
Restart only for a demonstrated technical necessity, such as changing permanent
Host/Navigation/Speech/native dependencies or enabling an unavailable reload
facility. Do not switch between Debug and Release after every UI iteration.
During an explicitly local UI-maintenance session, retain the opt-in reloadable
development runtime when needed for continued testing; shipped builds still
default to Release with developer tools disabled. Record runtime/profile and
any unavoidable restart, preserve current choices, and do not substitute a
cached or fabricated game screen. Commit verified updates without pushing or
publishing unless separately requested.

On tool/function errors, retry a safe authorized operation before giving up.
Check whether the first attempt already succeeded before repeating a mutation,
so commands, selections or messages are not duplicated. Use bounded retries for
transient failures; respect policy denials rather than bypassing their controls.
The user explicitly requested another Companion launch after F211's rejection;
that retry succeeded as Companion24508/watch28440, with the game unchanged.

## Pre-career club profile groups — F213

Current GameCreationLoadingScreen/ClubProfileContent is the user's Barcelona
pre-career profile. TeamInfoDetailsTemplate owns six genuine groups: kits3,
board culture6, supporter culture6, facts6, cups3 and rivals2. ClubProfileGroups
reuses live TextListItem/JoinedTextItem, native headings and exact source/row
ownership. Split culture only on actual SIText newlines; preserve complete
SITextLink source/record/availability guards, ordinary controls and partial-list
fallback. Keep the real reputation indicator as explicitly requested. Scoped
text/control comparison, all3tab roundtrips,3axe audits and78profile/spacing
cases pass; full suites/manual NVDA not rerun. Never activate Iniciar Carreira
for this refinement. Same game28440, local Debug/tools=true; final module and
sole reopened Companion are recorded in session progress. Commit only.

## Biography add-club caption — F212

ManagerPersonaDetailsScreenContainer/FavouriteClubStep's add-favourite-club
component owns an icon button beside a localized SIText. ButtonAdapter reads
that exact native caption before its icon fallback; retain the existing page
and command. The user's follow-up omits only its duplicated sibling caption
through the panel profile. Scoped DOM comparison changes only this button name;
keyboard add/remove of the new empty row preserves the original club. No full
suites rerun by explicit user request. Same game28440, local Debug/tools=true;
the latest module is recorded in session progress. Companion8172/watch28440 reopened.
Permanent hashes remain exact. Preserve the recorded build-revision/SourceLink
metadata when reproducing these unchanged permanent development assemblies;
do not weaken reload guards or restart merely because Git metadata changed.

## Native setup summary and editor — F211

Current unsaved setup remains Configuração do Jogo: Barcelona men, Medium40190,
13July2026 and ESP/FRA/ENG/ITA. GameCreationSummary reuses native form tables,
live values and original dropdown commands; legend text requires actual icon
identity. Keep exact row/list completeness, division counts, native availability
and fallback/paging guards. Club/date headings are informational, with the edit
button outside headings. Fourteen original selections and the complete transfer/
progression cards remain equal to their captures; actual France view-only/inverse,
exact cancel focus and6axe audits pass.1658C#/89JS cases and Release compilation
pass; no career creation/manual NVDA. One initial restart enables reload; final
game28440/module5896f5ae-c1a0-4e50-8010-f6715ce12464 stays local Debug/tools=true
for continued live UI editing. Do not reinstall Release merely to end an iteration.
See session/testing records for receipts, handoff and conditional limits.

## Quick Start native refinement — F210

GameCreationQuickStart now omits only its decorative LeagueBackground SIImage,
uses its own constant localized SIText Sem emprego instead of the English rename
or enclosing group heading, and retains20native club-selection buttons. Discover
the actual GridSelector/list/realized item before exposing that existing native
selection action; do not force CanSubmit or ordinary SIButton callbacks. Keep
switch/card captions, other readonly buttons and native disabled state intact.
Debug191e047c confirms actual grid index0→1→0. Final Release8e7941fe/game34572
passes the20choices/inverse/cross-column case, checkbox inverse, country popup/
focus,3tabs and Preferences with4clean axe audits; all original17controls/values/
readable content remain, with20restored club buttons.1658C#/89JS pass. Canonical
receipt has259exact files; temporary source Debug is removed and tools=false.
Sole normal visible Companion21560/watch34572 is on Quick Start, Clube/England/
Premier League/Arsenal, Sem emprego unchecked. Do not activate Next/create a
career without a new request. Source-only commits; no push/release/private update.

## Steam 27.1 source compatibility correction — F209

The latest request authorizes fixing the current game update and committing only;
do not infer push, release/tag or private-reference publication authorization.
Steam26620374/game27.1.0.2505117 retains Unity6000.3.18f1/metadata39. Published
0.1.1's full contract refuses36types although unchanged production UI source
compiles. Capture actual method/field signatures plus literal reflection and
Harmony attribute targets; preserve base/layout/interfaces/enums, exact required
signatures and all loader/native-pair/fresh-interop guards. Current contract is
458types/5,179members. Future matching API updates may load without rebuilding;
do not promise arbitrary Unity/metadata/API versions or native semantics.

Final local Release is receipt-installed with259verified files. Cold MainMenu,
What's New/Preferences/load-dialog actions and exact focus pass4axe audits. Men's
FC Porto6July2026 QA Squad32rows/selection, database50-row paging/page replacement/
all10000/clear and Tactics33rows/four views pass3more audits. The save hash is
unchanged; game20904/sole normal Companion4152 remains at MainMenu.1658C#/64installer/
89JS checks pass. Two driver expectations were corrected (native caption case;
clean career returns directly without a save prompt), with earlier failures kept.
An automatic compound-command refusal was recorded; separate read-only checks
and a fixed-path normal Companion launch passed. Public assets/private pin remain
unchanged. See session/testing and artifacts/current-verification.json.

## Published 0.1.1 / installer 1.0.4 — F208

The maintainer explicitly authorized the release, superseding the preceding
table-trial no-commit restriction. Public v0.1.1 is exact source22dfbddd6f1c54433c8e513a709fae2c33c8fbf1,
hosted43772243508, publication43773043909. All eight public downloads equal the
selected original assets; v0.1.0/tag2a6773ce and its eight assets remain unchanged.
Private compiler ZIP/main/pin is88df2f483130877ca7efc0d8c5e2c5edee945aad.

The Xbox0.9.2435.0 Application refusal is reproduced against actual preserved
references and corrected without dropping required-signature/freshness guards.
One canonical ZIP uses `by-store`: engine1.0.4 installs winhttp.dll for Xbox and
version.dll otherwise, retaining exact ownership, safe migration and rollback.
Both actual reference sets pass the final hosted458-type/24,535-member contract;
production source compiles against both. A new live Xbox launch remains pending.

Exact final Steam package is receipt-installed (259 exact files), version0.1.1,
Plugin5e0a19d8-380c-4e44-afdb-8424c1b4d3ea. Cold native menu/preferences/load-dialog
actions and four axe audits pass; men's QA Squad rapid selections, database page
selection/global10000/clear and Tactics pass with two further axe audits. The
6 July2026 09:00 save remains byte-identical. Final game30320/sole normal
Companion16784 is at MainMenu. No manual NVDA or complete-career claim. Host's
attribute and health version are now generated from the central mod Version.
The initial automatic launch rejection was recorded; after the maintainer's
explicit retry request, normal Steam launch succeeded. See current verification
and session progress for cleanup and the two previously blocked private copies.

Post-release cleanup removed21 recognized generated outputs/1,889,369,959 bytes
(1.76GiB), retaining source, receipts, SDK10, Prism, baseline, installed0.1.1 and
saves. Consolidated evidence is artifacts/current-verification.json (schema3).
The two old .tools/reference-refresh copies (278,890,725 bytes/266MiB) remain
under the preceding automatic-review deletion rejection; do not bypass it.

## Authorized 0.1.1 and installer 1.0.4 release

The latest user request supersedes the earlier trial's no-commit/publication
restriction: integrate the table improvements, correct Xbox coexistence, update
the private compiler-reference ZIP and publish mod0.1.1/installer1.0.4 after
verification. The reported Xbox0.9.2435.0 rejection is reproduced exactly against
preserved real references: Application's unused Steam-only advertising method
was included in the old overbroad contract. Capture actual binary member usage
for that audited direct-only Unity API; retain other public/reflection contracts,
fresh-interop/loader/native-pair guards and actual required-signature refusal.
Canonical distribution proxy is mapped by store at install and runtime guard:
Xbox winhttp.dll, otherwise version.dll, one pinned proxy only, guarded migration
and rollback. Local Xbox/Steam compilation/API and installer cases are separate
from a new Xbox live launch, which remains unavailable after uninstalling Xbox.
Keep the original0.1.0 assets/tag intact; this request authorizes a new0.1.1.

## Local upstream 0.2.17 table trial — no publication

The latest request authorizes local upstream performance/selection trials and
creation of a men's QA career, explicitly without commits. Changes are left on
codex/upstream-0217-table-trial; do not publish or infer release authorization.
Final Release9573a8ad passes scoped table/checkbox/focus/three-axe regression;
same-checkpoint median body times improve9% Squad/15% Tactics/12% Player Database.
Keep FM27 record guards and the shared reader/Many-selector gate: native Items
are only ordinal integers, never player identity.89 JS/1644 C# cases pass.
The exact public12107ea9 runtime/259 receipt files and original receipt bytes
are restored; game closed. One named men's QA save/native backup is retained
outside the project. Recognized generated outputs are cleaned after evidence
consolidation. Automatic review blocked broad custom cleanup; two private
.tools/reference-refresh-* copies remain preserved (about266MiB), not deleted
through another mechanism. See session progress for the exact cleanup boundary.
Local compiler-reference auto-refresh is disabled; its accidental sole private
commit was lease-restored to da9a5dd. See the latest session/testing records.

## Complete language parity requirement

The latest user correction requires the complete manual in all twenty languages:
the same paragraphs, sections, steps, references and shortcuts, fully translated.
Never provide shorter editions or add beginner material only to selected locales.
English is canonical; docs/user/guide-contract.cjs and translations.json enforce
content-unit, source revision, link and shortcut parity during HTML generation.
Update every locale with a source change; do not refresh revision stamps to hide
missing translation. Native-speaker qualification remains distinct from these
structural checks. The earlier F207 partial-language scope below is superseded.

This correction is public in installer1.0.3 and the full standalone/canonical
guide from fda06fb4f122b88b5063deaf43d5f17b3cc38630, hosted43753402566 and
documentation43753402513. All20 editions have14 sections/257 content units/eight
identical reference targets. Eight contract cases,59 installer cases and all20
browser editions pass. Exact complete HTML bytes were verified inside the
original hosted EXE. All eight public downloads pass full verification; mod ZIP,
source ZIP, manifest, build-info and tag remain exact2a6773ce. Both current1.0.3
and original1.0.1 Core retrieve the complete canonical manual; old Core discovers
the exact new installer. Source/player/game files were not reinstalled.

## Installer and guide follow-up — F207

Installer1.0.2 and the earlier manual were published from d7d2e9a/hosted43751083467;
mod0.1.0 payload/source ZIP/manifest/build-info/tag remain exact2a6773ce bytes.
This second explicit request authorized only the engine and separately requested
manual, not a new mod package/tag.59 installer cases and all20 guide browser
editions pass; startup checks now ask only for an actual newer engine, and the
same installed version has one Repair action. Public notes must stay player-facing.
Independent engine metadata records sourceCommit/buildRunId; don't compare its
version/source to the historical mod source ZIP as though they were rebuilt together.
The exact original1.0.1 Core completed a real public1.0.2 helper update in an
isolated host. The user's original Downloads1.0.1 EXE/PID4036 remains untouched
for their personal GUI test: it requires Update installer; automatic startup offers
begin in1.0.2. Current game receipt/Host unchanged; no game running. Xbox retest
is deferred at the user's request after uninstalling it. Expanded beginner
chapters are English/pt-BR/pt-PT; twenty core editions retain their own language.
See current session/distribution/testing records; no manual NVDA qualification.

## Current Steam baseline — F206

Steam is the primary target by the maintainer's latest explicit request. Steam
build26577676/game27.0.1.2503222 uses Unity6000.3.18f1/metadata39, as did Xbox.
The original WinHTTP Doorstop proxy stalls native startup even when Doorstop is
disabled. The upstream-supported byte-identical version.dll proxy fixes the
observed startup path. Never patch native WaitForActivation/licensing or install
both proxies. Installer1.0.1 migrates only its unchanged owned old proxy, preserving
shared/modified files and transaction rollback. Compatible Xbox APIs remain
accepted; the alternate proxy on Xbox is not newly live-qualified.

The maintainer explicitly authorized replacing the existing0.1.0 assets and tag
target without increasing the mod version. That one-time replacement is complete:
source2a6773ce2dbb2e1434f5dca3b897ae36720db0c5 / hosted43745356921 / public
core12107ea9. All eight public assets are verified, and exact hosted bytes pass
Steam cold startup and native MainMenu/What's New/Preferences/load-dialog actions,
focus and four axe audits. Current game21752 remains at MainMenu with normal sole
Companion10724/watch21752. No save/career was loaded. Preserve this handoff; do not
load historical women's checkpoints or claim full-career/manual NVDA coverage.
See session progress for current evidence; older Xbox career/PID statements below
describe their own historical sessions. No future same-version overwrite is implied.

## Public GitHub repository maintenance

- The public repository is `leoguimaoficial/Football-Manager-2027-Access`, with
  `main` as its default branch. Keep main at the latest verified stable
  development baseline; do not push broken, untested or partially integrated
  experiments. Implement locally or on a development branch, verify relevant
  behavior and accessibility, update documentation, then commit and synchronize
  the verified source through the normal Git workflow. No automation is required.
- Record notable features, fixes and user-visible improvements in CHANGELOG.md
  during the relevant work. Keep unreleased changes under Unreleased, group
  related changes and explain the player's experience where possible. Do not
  invent historical changes or release dates. Create a versioned entry only
  when that version is actually being released.
- Keep README.md aligned with actual status and evidence. The user explicitly
  authorized the first public 0.1.0 release on 2026-11-15. Keep player download
  links and versioned documentation aligned with the published assets. Preserve
  developer instructions separately and do not advertise incomplete features.
- Maintain consistent component versions. Do not create release tags or GitHub
  Releases without explicit authorization; initial repository publication does
  not authorize either.
- Preserve FM26 Access attribution, DnDeezNuts's original contribution, GPL and
  dependency obligations. Accessibility is the primary requirement; preserve
  established Companion contracts and reuse proven FM26 components, adapting
  only demonstrated FM27 differences.
- Write GitHub documentation in English, preserving game localization and
  verbatim legal notices. Keep existing useful implementation documentation;
  add guides only when needed as the project matures.
- Inspect staged content and any history being published for credentials,
  personal data, proprietary game files and unnecessary generated artifacts.
  Keep the exact required licensed Prism redistributable exception. Never
  publish local game/interop/loader/compiler binaries, saves or receipts.
- Keep this initial repository lightweight: no new workflows, release/build
  automation, templates, distribution packages or speculative guides unless
  separately requested.

## Standing audit request and continuity

Latest source configuration defaults to Release and FM27DeveloperTools=false,
including Debug without explicit opt-in. Release must refuse developer tools.
Production omits developer routes, probes, trace/event/speech recording, startup
self-tests, DOM reports and symbols; preserve normal accessibility/health/error
operations. The companion disables WebView developer tools. Source/player
installers share console-off/Fatal-Error-Warning logging with separate receipts.
BepInEx/game binaries and the optional local mcs compiler stay outside Git/source
archives; keep the exact required Prism redistributable/license exception.
The active men's-career qualification runtime is explicit Debug/tools=true
(Plugin853533d4/game2676); permanent files were receipt-reinstalled after the
F186 diagnostic crash. Final Release is built/inspected, not cold-qualified.
Host/Speech changes still require a closed-game receipt-aware installation.

F205 separates actual arrival titles from internal document/bookkeeping fallback.
Shared ServerText.ReadTitle keeps the existing HTML/title contract; panel open,
return and reload announcements use GetAnnouncementTitle without raw PanelID
name/Screen fallback. An unavailable native title means no automatic speech,
not a delayed first-control/page read. Preserve real short titles, explicit
cursor/Alt+I speech and action feedback. Three AddNationsModal reopens are silent
while their heading remains Adicionar Nações; real Configuração Avançada returns
and the custom-database editor pass with unchanged setup values. See progress.

F204 observes ordinary SIButton command readiness in the existing bounded
ScreenWalker shape/settle contract. Shared native confirmation callbacks can
arrive after captions/children, changing readonly content into buttons without
a visual-tree change. Preserve actual CanSubmit/Events/custom-action rules;
never force command availability or treat every visual button as actionable.
Keep normal selection/disabled updates local and streamed-row identity separate.
Six real exit-confirmation open/cancel cycles heal automatically without F5;
the original return-to-start prompt remains open with all three native buttons.
See session progress for exact evidence and untested dialog variants.

F203 extends the original headerless OverviewHeader presentation to the actual
ContinuePanel half/full-time command ribbon. Preserve its controls, scoreboard
and report headings; do not expose the synthetic Navigation heading there.
Actual half-time DOM at 45:00 preserves all 20 controls. The audio audit finds
all 25 WAV assets identical to FM26 and all 23 active sounds decoded in the sole
original test client. Air events and a nonzero offline-rendered signal are
observed, but actual WebView/device audibility and every live cue remain unproved.
Preserve existing audio calibration and saved disabled drone/pressure switches.

F202 adapts the original MatchPreferencesCard profile to actual FM27 structure:
omit only the five decorative HighlightModes radial glyphs, promote native
section captions and use the recovered official checkbox labels instead of
obsolete English renames. Keep the original radio/checkbox/slider/dropdown HTML
and all35 native controls. SegmentedOptionAdapter reuses ButtonAdapter's actual
active-style resolver before its inherited solid-fill fallback, fixing missing
Fullscreen selection.20 native/DOM snapshots and inverse/reopen checks retain
all original settings and paused9:46; no Instant Result or match resume. Final
screen is the native preferences card for user inspection. See session progress.

F201 confirms the original FM26 MatchStatsCard comparison during the actual
paused match, not only after full time. Both native Ver estatísticas openers
retain AFS/FC Porto columns and key/advanced tabs. The extra main landmark was
an FM27 overlay wrapper, not native heading text; use a neutral div while
retaining all overlay/dialog identity, native headings, background suppression
and focus/return handling. Both openers, tabs, Close/Escape and exact focus pass
with the score and paused3:06 unchanged. The reported earlier pre-pitch moment
was not replayed; do not claim that specific phase or manual NVDA qualification.

F200 repairs the actual TeamTalkPanel PreMatchTable load failure. Its inline
DynamicReference has real MatchPlayer/Team references and an unregistered native
context key; do not parse it as a set-piece taker or resolve every key by name.
Bound the specialized taker identity to its real component and retain other
inline rows' direct reference fields with their original numeric context keys.
All25 current players/reactions and automatic group/bulk-selection updates pass
with actual native names, checked state and record guards. Keep FM26's checkbox/
Select all/Clear selection contract. Plantel is natively disabled by SIEnabled
Squad; never force it enabled. Ended with empty selection/Individual selected,
unchanged delivered talk and no agent Ir para o Campo activation. At final
handoff the actual normal Companion/native tree instead show OverviewPrototype,
AFS0–0FCP at3:06 paused. Preserve that current screen; do not infer who caused
the transition from a tool input-detected observation.

F199 omits TeamSelectionTitleBar's readonly SIText/MainTabText through the
ordinary profile hide pattern, retaining FullScreenTeamSelection's real h2.
The former duplicated Escolher equipa / Escolher Equipa. A single heading,
heading focus, FM Menu open/cancel/origin focus, retained table and untouched
match-entry button pass on29b88b93/game2676. No native text/command changed.

F198 extends the demonstrated TacticalPlannerSubsBlock omission to its actual
FullScreenTeamSelection owner at the user's request. Keep all native table
reserve controls and the real match-entry button. Four pitch modes,15 table
slots, candidate-menu cancellation and native player-picker open/close pass
without a lineup change. Three read-only refreshes take1.6–2s before delivery,
primarily native table harvesting; client completion follows within45ms in the
sole headless production client. No idle refresh loop over12s or client/transport
failures were observed. This is scoped evidence, not an all-game performance
claim. Direct temporary WebView debugging was rejected by automatic review with
`blocked by policy`; no bypass attempted. See session progress for limits.

F197 adds the existing OverviewTitleBar FM Menu rename to TeamSelectionTitleBar,
matched by actual SIDropdown/FMMenuDropdown ancestry. That menu was borrowing
the adjacent Ir para o Jogo caption. Keep the real match-entry button unchanged.
Current screen is FullScreenTeamSelection with Ir para o Jogo available; do not
activate it. Actual native menu open/cancel and exact origin focus pass, with
the lineup retained. Runtime3f792462/game2676; see session progress for receipts.

Latest user-requested men's checkpoint is11 July2026 at16:00, AFS v FC Porto
friendly, CompetitionFixturesTool with enabled Confirmar Equipa. The user asked
to advance only until that entry control and wants to test the match personally:
do not activate it or submit the team without new authorization. No match was
entered. Normal Companion15620/watch2676 is restored. Runtime remainsb63f6f3a.
Routine required setup/progression choices are recorded in session progress;
loan offers were left undecided and permanent B-team delegation was cancelled.

F196 observes the user's current ClubSite on unchangedb63f6f3a/game2676. Both
transfer-history tables natively display PENÁLTIS above player names; actual
SIText ancestry and game screenshot corroborate it. Do not silently replace
official native captions. News retains FM26's inline-short/Alt+I-long contract;
two real keyboard describe/speech repetitions pass with stable body/focus and
no native game command. Companion13284 is restored on ClubSite; Confirmar Equipa
remains untouched. See session progress/known issues for the native caption
finding, excluded screenshot-tool observation and limited current-news sample.

F195 restores FM26's two TacticalPlannerTool substitutes-strip hide rules,
including title/count and deep NoPlayer controls, at the user's request.
FM27's anonymous TacticalPlannerSubsBlock template omitted through the shared
classifier only in TacticalPlannerTool; legacy name/path rules alone miss it.
Keep actual table player dropdowns, XIButton, PI and role commands intact. F194's
empty Name-cell "No Choices" observation did not establish that the table could
not choose reserves: the occupied table row offers candidates and the actual
native player-picker destination. Do not re-expose a redundant substitute strip
on that earlier rationale. The current men's lineup has11 starters/14 reserves;
preserve it and qualify opening/cancellation without selecting/confirming players.

F194 audits men's FC Porto TacticalPlannerTool. Both uses two independently
scoped original FM26 editable pitches under actual native phase headings;
Panoramic retains the original FM26 placeholder by explicit user request.
Preserve full person/tactic/phase ownership and exact second-pitch focus return.
Player Instructions raster-density recognition, native position/substitute
pickers, split role details and real embedded player links are restored. Modern
TeamInstructions uses actual native instruction IDs, complete list counts and
full tactic/slot context; compound entries keep their native open action rather
than invented translated secondary fields. Readonly no-command meters/footer,
captioned role/position/binary preferred-foot artwork retain actual text once.
The native PI card initially opens IP even from OOP: preserve its actual default
and own phase tabs. See docs/FM27_TACTICS_AUDIT.md for exact qualification cohorts
and remaining match-only/value-commit/conditional/manual-NVDA limits. No tactic,
lineup, role, instruction or formation choice was committed during this audit.

F193 distinguishes native overlay dismissal from menu-history traversal. Capture
the actual interactive overlay owner immediately before the existing Back command;
confirm its departure from native Open/Closing collections rather than waiting
for a new history index. Keep real history landing/timeout errors, one dispatch,
generation/deadline and exact-source guards. Five Global Search closes (Back,
Escape, Alt+[; Squad/Portal) and real senior-squad history Back pass through the
production client on794af61b/game2676. Normal Companion7532 reopened; Squad was
restored after the test, with Messages observed later (no attribution of input).
No manual NVDA claim; performance experiments remain reverted/deferred.

Latest user steering stops the general performance experiments and requests the
previous native/FM26 behavior. All trial optimization changes were reverted to
the exact pre-experiment F192 source, including native queries, type/interface
metadata, menu-field lookup and profile matching. Temporary profiling code and
three trial verification helpers were removed. The rollback restored7eae2261/game2676;
F188-F192 accessibility corrections remain. Do not resume optimization without
a new request or claim the measurements prove an engine-only cause.

F192 follows the user's overview-content report. Keep Dynamics and ordinary
action tiles on their existing Alt+I contract (explicit latest steering). Native
title-link-button headers now have a separate readonly live h3 plus the unchanged
ordinary command. LinkHasCommandButton counts only real retained native commands:
an image omitted by paired-entity presentation cannot also suppress its caption.
Full calendar readonly fixture events with no SIButton retain their native content;
their paired team/competition badges require matching actual Event/caption record
identity. Nonempty event-list shells with zero bindings remain provisional through
the original bounded recovery; genuinely empty days do not. See F192 session
progress for six main-overview captures, three repeated Training entries and two
actual destination/Back checks. Normal Companion4036 is restored on Squad overview;
no keyboard/manual NVDA or all-conditional-state qualification is claimed.

F191 audits Youth Setup actions on men's FC Porto/d28a5d60/game2676. Overview's
10 native advice rows are nonactionable with hidden action wrappers. Actual
Sub-19 and B captures each retain two Apply development advice buttons in their
own table cells; no visible omitted advice command was demonstrated. Promotion
is already exposed through the actual player menu: Shift+F10, Plantel, FC Porto
(João Afonso checked). Do not invent a permanent Promote button or enable hidden
advice. No business leaf was executed; team-tab flag probes sample realized rows,
not all harvested records. See artifacts/youth-actions-verification.json and the
session progress. F115 remains deferred.

F190 restores FM26's quiet message prose/title/metadata. The user's final explicit
clarification keeps the presentation paragraph readonly (including person names)
but retains real player/staff links in Important People and useful native lists/
tables. Use the actual reading-pane and native component ownership; no club/name
caption lists or global link removal. Preserve whole native text, body focus,
source/record guards, actions and F188 grouping. An initial overbroad removal of
person links was corrected immediately; do not reinstate it. Actual final message
DOM has zero body links, three important-person links and six total buttons.
The all-message driver stopped before commands when its initial screen changed;
do not claim a new complete11message pass. See current session/testing evidence.
The squad Actions control is natively disabled with zero selected players:
actual checkbox selection enabled it, and the inverse restored0/disabled. Do not
force enable it or confuse this native prerequisite with a mapping failure.

F189 prevents the blocked parent from being rendered/focused while a covering
native popup is opening or replacing itself. PanelManager.Open can already own
the incoming Card/ModalDialog with IsLoading=true while the outgoing instance is
Closing. Observe that current native lifecycle on Unity dispatches, with a bounded
wait; do not cache game state or replay the action. Revalidate actual exclusive
foreground Pointers after streamed harvesting. Preserve dedicated loading/HUD
behavior and real close/origin return. The original client focus/refresh code
remains unchanged. Real tutorial steps1–7 had10observed transitions with no
background body/focus; final252d checks summary/neutral/Close, holiday Cancel and
exact origin return, and tutorial reopen. Native summary7 has no Previous;
Finalize was not activated. The normal sole Companion is reopened at7/7.
No manual NVDA claim; see docs/FM27_SESSION_PROGRESS.md for version boundaries.

F188 restores native message section/list membership in the shared introduction
schema: live purpose/topics/important-people headings, one list item per topic
and one per person with that person's actual link and description. Topics and
people are independent native lists; never associate them by ordinal or inferred
player role. The responsibilities variant wraps purpose in one SIVisible. Only
consolidate complete realised person lists; retain original partial-list paging,
all text/order/actions/menus/identity guards and Alt+I. All11existing men's
messages and all3squad player profile/Back paths pass through native commands
and the sole Companion's reported DOM. No new frontend keyboard/axe/manual NVDA
qualification is claimed. See docs/FM26_MESSAGE_PARITY.md and session progress.

F187 restores FM26's empty-message-list contract after the FM27 render-time
RefreshMessagesTable re-read: preserve the provisional marker, then omit a table
with zero rows. Keep the inbox item across an unfinished walk so late rows can
heal. Do not restore the upstream early-walk empty return in FM27. Preserve all
message metadata, body/actions, native read/filter rules, source focus, identity
and confirmed-body guards. See docs/FM26_MESSAGE_PARITY.md and the live complete
11-message read/close regression; no manual NVDA evidence is claimed.

F186 expands paired-entity presentation to bounded native club/team ownership,
portrait, country and competition components. Preserve distinct country/team
destinations and club/player actions; equal captions alone are never identity.
Readonly single-name copies use the real inline-fragment contract, including
late native button captions. Direct and VisualFunction binding payloads must
only be inspected under the actual BindingMethodKind; the F186 dump identifies
a diagnostic Request.get_Value crash from reading the wrong native state.
See docs/FM27_ENTITY_PRESENTATION_AUDIT.md for current evidence and scope.

Latest speech/UI steering keeps short actual native titles, including Alt+number,
without automatic first-control/image or whole-page reading. Complete background
silence was superseded. Messages' All/New/Tasks/Unread are ordinary native-backed
buttons with aria-pressed; other tabs retain FM26 TabBarHtml. Preserve Alt+I's
original describe/speak path, not descriptions inserted into labels or the DOM.
Consume a history-focus handoff only after its exact target actually lands;
retain pending unavailable targets and input/owner guards. Paired club image/text
actions consolidate only within the demonstrated component and actual bound
Club/Team-to-Club identity, preserving named links, menus and separate contexts.
NativeTreeQuery is materialized per Unity dispatch; preserve native order,
ancestor visibility, uniqueness and record checks. Never cache game state or
weaken confirmed-body/message identity barriers to reduce opening latency.

Latest user steering defers F115 investigation for now and requests companion
reopening, generated-workspace cleanup and GitHub source preparation. Do not
resume the loan investigation during this cleanup. The user explicitly authorized
deleting all local saved games, superseding the earlier preservation restriction
for this one operation; automatic approval review rejected that deletion with
`blocked by policy`. All 55 saves remain. Do not bypass that rejection or claim
they were removed. Companion lifecycle/runtime evidence is in session progress.
Generated outputs were removed after consolidating current verification into
ignored artifacts/current-verification.json; install receipts, the pinned SDK10,
pristine FM26 reference and source/legal files are retained. Historical raw
artifact/package paths below may no longer exist because this cleanup was explicit.

Read docs/requests/FM27_MASTER_PROMPT.pt-BR.txt for the complete user-authored
audit request and docs/FM27_SESSION_PROGRESS.md for current evidence and next
actions. The archived request deliberately preserves its original Portuguese;
maintained implementation/coverage documentation remains English. Do not replace
implementation with a plan, stop after the first successful screen/build/test,
or remove unresolved issues merely to claim zero known problems. Continue
actionable investigation, implementation and real-game regression work within
the user's authorization. Keep each newly discovered screen/action in the
coverage record and distinguish implemented, partially tested and validated.

The user explicitly requested no further routine questions and waived NVDA
testing in this session: validate through the production companion and native
game, including while Windows is locked. Do not claim manual NVDA evidence.
The latest user steering excludes graphical appearance/clothing customization
from the current audit. Preserve the inherited FM26 behavior there; continue
functional game accessibility and retain shared native type-safety fixes.
All real-game tests in this continuation must use the men's career. The current
FC Porto men's QA checkpoints are recorded in session progress. Do not load the
historical women's checkpoints or inherit their results as current male evidence.
Apply and test actionable defects as they are found during regression; do not
defer an identified correction merely to finish a long diagnostic walkthrough.
Tool failures or reported interruptions must be recorded as tool observations,
not asserted as physical user actions without confirmation. The user explicitly
resumed work after the tool's disputed Escape interruption.

## Architecture and documentation

The latest user clarification requires informative headings only: render buttons
outside h1–h6. Preserve the complete FM26 label composition, including inline
recent-save data and the inherited Alt I hint for long descriptions. Do not reduce
buttons to bare primary labels. Ordinary action tiles retain ButtonAdapter;
rich native bodies keep their actual tables/links and a separate ordinary open
action. Nested visual call-to-action SIButtons with neither Events nor a custom
m_clickableAction are not independent commands; never deduplicate by caption.
Identify the owned companion from the running game's actual ExecutablePath and
watch-pid. Xbox's WindowsApps alias can differ from its configured XboxGames
path. Do not overlap an auxiliary UI client with the real companion.

FM27 Access derives from FM26 Access 0.2.16, commit
4d38a0256f29b97376845ef59edfcd64d7f165ed. The pristine local baseline is
.upstream/fm26 (ignored). Preserve original authors, GPL and dependency notices.
Keep the original five-project solution: Host, Plugin, Navigation, Speech, Tests.
CompanionApp is a separate WebView2 shell. Host owns permanent Unity injection,
the pump, Prism, speech initialization, companion launch and IHostBridge. It loads
the complete reloadable Plugin directly from bytes. No parallel bootstrap, Smoke
plugin, prototype UI or fixture server. tools/game-inspect is an offline utility.

All maintained project documentation must be in English. Official game strings
remain in the selected game language. Preserve mod localization and verbatim legal
notices. Mod-only text uses English as its base and shared localization mechanisms.

## Permanent fidelity and accessibility policy

FM27 is the sole source of truth for screen structure, text, translations, assets,
data, state, commands and business rules. FM26 Access is the primary source for
architecture, code, semantic HTML and accessible interaction contracts. Investigate
the original implementation, docs, registrations and tests before adding components.
Choose REUSE EXACT, then REUSE WITH ADAPTER, then EXTEND FM26 PATTERN, then NEW ONLY
IF REQUIRED by a demonstrated native difference. Do not redesign mature HTML.
Use .agents/skills/fm26-ui-parity/SKILL.md for interface/action changes.

Read docs/README.md, docs/UI modification guide.md and docs/fm27-migration.md first.
Inspect the real FM27 screen visually and through its native tree/model. Screenshots
are layout evidence, never data/action substitutes. Keep WebView2, semantic HTML,
JavaScript, loopback HTTP and SSE; do not substitute OCR or mouse automation.
Preserve native order, grouping, context, meaning and all functionality. Maintain
useful visual presentation for low vision. Do not invent game controls or omit
information to reduce steps. Accessibility helpers inherited from FM26 must explain
their purpose and not replace native search/actions. Extract official strings and
assets from FM27; investigate failures instead of translating silently. Name
informative icons, ignore decorative ones and never redistribute proprietary assets.

Preserve messages, attachments, subject/sender/date/read state, categories, filters,
details and actions. Preserve headings, landmarks, lists, real tables, row/column
headers, sorting, selection, pagination, controls in cells, labels and fieldsets.
Do not flatten them into paragraphs or replace ordinary tables with ARIA grids.
An in-flight body can replace registered native handles before its HTML commits.
Defer an undispatched message open through the existing confirmed-body barrier,
then resolve the same actual NewsItem ID uniquely in the current inbox. New input,
changed native owner, ambiguity or expiry cancels that intent. Never replay an
already dispatched command; keep native stale/identity checks. Message shape
observation includes the native button Pointer, and a hidden/detached cached list
is provisional replacement content rather than a source of live row commands.
The inverse race matters too: coalesce body reads while dispatched message opens
await their replies, then flush after the final reply, including transport
uncertainty. Capture origin and validated activation in the same Unity dispatch.
Use semantic HTML/native controls first, ARIA where needed, and WCAG 2.2 AA.

General tables use StreamedTableLoader.PageRows = 50, harvesting across frames.
Zero-binding virtualized body rows remain pending; optional empty footer cells do
not. Preserve recovery for actual late footer bindings. A matching post-harvest
structural baseline does not certify that a provisional body delivered all data.
Selected-fixture summaries retain the FM26 event-table contract and real live
player links. Preserve native home/away associations, localized rating values
and the actual numeric PlayerEvents glyphs; unnamed substitution/card images
in those bound rows are informative. Consolidate only a demonstrated schema
with complete native list counts; preserve original walking/paging otherwise.
Player banners retain their inherited field/value table and native order. Standalone
native menu actions and compound rating/report actions with their own captions
use the ordinary control renderer in full-width action cells, not empty data-field
headers. Known data-field anchors retain precedence; do not disguise an unknown
scalar field as an action or invent a label.
Independent native table selections must use independent HTML radio groups;
reuse the ordinary per-table naming contract and explicit native RadioGroup
override. A page-wide name erases another table's checked property even after
authoritative refresh. Anonymous formation markers are positions, not unnamed
players: require their own visible template and native Position record; preserve
the inherited spatial geometry without inventing identities or actions.
A realized native window is not an HTML page. Reuse TablePaging, TablePages,
TablePagerHtml and StreamedTableReader; specialized readers retain their contracts.
Preferences modes/categories use TabBarItem → RenderTabBar → TabBarHtml.Build:
tablist, button role=tab and native aria-selected. Navigation tabs are not radios.
RadioGroupItem/input type=radio remains for actual form choices. Reuse typed form
adapters and the common label resolver; preserve label, value, help, state and focus.
When consolidating a form into a table, recover native labels already folded into
the control before naming it by its column. Native table dropdowns can draw their
value beside an arrow-only SelectionField; a localized constant can still be a
value. Reuse the actual column/value contract. Fold only the same native single
text by ancestry when a column label exists and no explicit rename applies;
preserve other controls, non-text information, paired names and form captions.
Asynchronous summary strips must emit
once per native strip Pointer even when their first value was absent at walk time;
track late native values/captions instead of suppressing the whole summary.
Same-shaped conditional text branches can own different native sources. Structural
observation must retain non-streamed text Pointer identity as well as readiness;
ordinary value changes remain local. Streamed-row recycling retains its separate
record/realization contract and must not cause identity-based refresh churn.
Switch wrappers may contain constant official captions as well as conditional
On/Off text. Resolve the native binding kind/function before bypassing their
own caption; never rename a real master switch after its group. SICheckBox.Value
is distinct from inherited Toggle.value; inspect the latter for checked state.
No per-caption, per-field or per-screen allowlists for ordinary widgets/actions.

SIButton uses ButtonAdapter.Activate/ServerHandles. Native state determines disabled.
Ordinary dropdown options retain native disabled state alongside their absolute
choice indices, including harvested windows/continuations. Recheck the realized
native row immediately before expand/select; harvested flags are presentation,
not permission to execute. Scroll an offscreen row once, then observe binding.
NewsItemButton also carries informative processing summaries. Native
CanSubmit=false with no Events/custom clickable action is not an inbox command.
Preserve subject/sender/date as text; real disabled commands retain control
semantics. Headline/MessageSender aliases belong to the shared message reader,
alongside full/compact inbox schemas. Observe late native command readiness and
retain the existing late-subject healing path.
An SIButton tile wrapper does not establish a real action: fixed native cards
can disable their wrapper. Reuse RenderTileActivator for heading semantics;
preserve the native title/data as readonly content when unavailable and check
carousel Open commands too. Diagnostics such as /read must not call BeginBody,
clear the production command/value registries, close a native dropdown or reset
editable-pitch state without replacing the companion document. Verify diagnostic
isolation against an actual open native dropdown and the existing registrations.
FM27 OpenSubtabEvent does not consume MainTabPanelID. An already open panel UID
crossing both entity and category enters its actual owning ribbon category once,
observes native category selection, then re-resolves the native subtab/entity.
Ordinary direct destinations and shortcuts retain their FM26 history contract.
Logical native menu destinations can open a shared generic panel with a different
PanelID (feedback is one observed case). Verify the actual bound category/content
and distinguish category tabs from nested audience filters before asserting a
navigation failure; do not force IDs or invent caption-based routing exceptions.
A selected destination can retain a different
local tab: resolve its real opening argument through native bindings and reuse
TabContext/TabItemAdapter, canonical option values and actual button Pointers.
Never infer numbers from const names, force panel reopening or replay navigation.
Root binding callbacks, unbind on return/shutdown, and revalidate foreground,
entity, generation and selection before commands. Same-UID native local-tab
activation must arm the inherited bounded shape-settle gate for late content.
Message keys retain their native list owner and actual NewsItem id, not the
recycled physical row path. A first-index overscan window is not necessarily
native scroll start: preserve existing newer paging until the viewport reaches
its real start, and accept unchanged rows plus that observed boundary as progress.
Returning from Portal to Messages changes the native list owner and HTML ids.
For a retained message, restore focus through its unique actual NewsItem id;
never guess by subject or reuse a DOM id now bound to another record. Selected
Unread deliberately keeps the inherited next-row/empty-filter return instead.
Release the preceding HTML stash after an observed modal close even when the
action body arrived before its SSE event. Keep newer input and owner guards.
Synthetic paging controls validate their real native scroll owner, panel and
ancestor visibility immediately before dispatch. An unavailable owner must return
a contextual refusal, never an Activated response after a silent native no-op.
Mapping failures are bugs: return contextual errors, not artificial disabled,
placeholders, invented strings or successful no-ops. Preserve value/destination
confirmation where applicable; menu actions are not value edits. Preserve parent
context and origin IDs across selection/return. Stale actions must not hit another
screen. Native conversation rows also recycle commands between questions: retain
question/answer context, reject stale handles and follow the new question using
the inherited readonly paragraph/Alt+I pattern. Do not assume every visible/open
panel is interactive or expose modal background.

For virtualized rows bound to native records, retain the actual reference identity
in cell keys and revalidate it after realization, immediately before commands and
while observing their result. A display index, caption or current assignee is not
record identity. Sorting/filtering must never retarget an old player command.
Virtualized dropdown opening scopes its first scroll to that explicit request.
Across-frame readiness reads must not repeat ScrollTo and restart native binding.
Keep actual row/reference/context checks and native disabled state; never force
enabled or replay selection. Test repeated full-harvest/open/cancel cycles.
Condition dates reuse DateField/CalendarGrid/DateSelectorSession through their
realized rule handle. Preserve the original DOM capability for calendar and apply,
captured native predicate validation during preparation/selection, and separate
adjusted-value confirmation after the own commit. Retain ordinary date behavior.
Styled radial gauges can pair directly with an SIText sibling; preserve that own
status/value and the separate field heading rather than borrowing/duplicating it.
Count/category legends can use fixed gauge artwork rather than numeric data.
For the demonstrated CoachAssignmentsTile_4x2 schema, pair each actual count with
its own severity through LabelValueItem/LiveValues; suppress only that redundant
glyph and retain the native detail action. Never infer a percentage or count unit.
The observed help-icon/field-caption/styled-gauge/status four-sibling layout uses
the same own-status pairing. Do not fold the field caption into the value twice.
Native page titles must prune hidden descendants and check ancestor visibility;
an invisible chrome label must never override the actual visible panel heading.
Native ImageAdapter can render its announcement as readonly paragraph text, so
image audits must inspect both real media and image-role text. The shared native
IndividualTraining Improvements/Regressions arrows are redundant only while their
own visible Title and Value are bound; preserve informative tooltips, other arrow
contexts and all native captions/counts. Never hide arbitrary images named Arrow.
Native search-rule references can themselves recycle between SAME-TYPE predicates.
Retain the full reference plus actual typed value/comparator/content context and
the DOM's scoped command capability; never adopt a newer registration silently
for an older DOM. Guard pending dropdown selection against its captured opening
condition too. Keep ordinary edit IDs stable; corroborate explicit move focus by
unique native predicate content, not duplicate captions or recycled slot IDs.
Fixture schedules use their actual listelement.Fixture reference, full native
ancestry and observed bound selection; never treat an opaque integer list model
as fixture identity. Informational header templates with no primary/menu callback
remain plain th text; preserve actual native sort and menu actions. A focused
radio/checkbox must receive authoritative checked-property updates during morph;
unfinished text-edit protection does not apply to checked state.
Calendar DateGrid cells also recycle across months. Scope their command IDs and
revalidation to actual bound Date/WeekStartDate GameDate identity; pointer, path,
display index and schedule caption alone must not retarget a stored command.
The native one-week template also uses DynamicReference (which derives Record)
with explicitly null Date/day number and a resolved DayOfTheWeek Header. It is
not a loading dated record. Its slot commands retain the actual reference plus
owner/binding scope and strongly hold/revalidate that reference; ReferenceID1 is
shared by all seven observed days, not unique day identity. Keep dated-month guards intact and test a
retained editor command against the current token before replacement HTML.
Revalidate native ancestry across streamed loads; hidden outgoing tables are
provisional replacement content, not an unavailable table in the current view.
Apply that render-time check to consolidated radio groups and tab bars too:
attached controls under a newly hidden ancestor can return blank or technical
captions while another table is harvested. Rewalk through the existing bounded
provisional recovery instead of registering outgoing controls beside the new set.
Each new explicit native action retains the existing bounded provisional recovery
allowance; automatic retries must never rearm themselves.

Native inline row records need their demonstrated schema adapter too. FM27 taker
rows bind {SetPieceType, SetPieceSide, Index, Player}: capture the real PersonReference
plus type/side, never the mutable ordinal. Reuse RegisterCellHandle for specialized
tables. The shared SetPieceTakersBlockTemplate asset has side-specific instance names
and a four-column native variant; use templateSource identity and the original table
contract. Constant formatted-caption bindings retain their actual TranslationID and
TranslationArg types; use live native SIText for formatted text, without reformatting
gender/player arguments or treating conditional On/Off text as a field caption.

Native game favorites and the inherited mod Ctrl editor are separate stores.
Expose the real BookmarksPopupWidget through the existing floating popup/tab/
form-table/window components; retain actual bound Record identity and pin state
on every command. Do not confuse a realized window or the mod's twelve slots with
native capacity. Deferred native popup closure retains its actual widget/session
and runs after native callbacks; never close a newly opened session or replay
navigation. Preserve the original Ctrl editor's genuine empty-state contract.

Alt+I uses original label/description resolution and /describe → /speak →
SpeechPipeline. Do not inject description text into the DOM or flatten help into
long labels. /describe reads the current snapshot and protects passwords.
Document language comes from native TranslationManager.CurrentLanguage captured
with the rendered body, not Windows/defaultCulture. Native resource names need
standard BCP47 conversion through DocumentLanguage; do not use them directly as
HTML lang. Preserve initial-shell and committed /body metadata updates, including
regional native aliases. Unknown custom resources remain explicitly und rather
than falsely English. Native selected-language changes require apply/reopen/inverse
checks and a fresh-client check; never set the game language through /eval.
Do not insert blanket implementation-coverage warnings or empty status regions
into normal screen reading. Keep useful loading, action and error feedback.
The first readonly native text matching a section's title shares the existing
section heading/live source; preserve later same-name content groups and controls.
If the speech request itself fails, retain one error-only accessible uncertainty
notice without copying its description/value, moving focus or replaying speech.
Only the latest request in the same native screen may update that notice; leave
the match commentary region and successful Prism path unchanged.

Live progress updates must synchronize the native caption, visible value and
aria-valuetext through the existing values stream. Budget-tile monetary labels
belong to their own amounts, not the adjacent visual bar; retain the real bar
fill without interpreting it as a spending ratio. Historical timeline selection
uses the native TimelineSeek/SISlider contract and takes effect on resume; do not
add an engine seek or derive official incident minutes from raw time slices.
Native checked inputs and state-tracked closed selects retain actual read-order
revisions across SSE, body morphs and full replacement. A later HTTP arrival is
not necessarily a newer native value. Keep loaded dropdown sessions intact;
never stamp the render time of an earlier swept/custom value as its read time.
While paused, the native clock can still describe the last played frame. Keep
the actual selected range position distinct from that clock in visible values,
aria-valuetext and help; never label a stale played time as the new selection.

Preserve Tab/Shift+Tab, Enter/Space, Escape, Home/End and component-specific arrows
and shortcuts. Never globally capture arrows, disrupt text editing or conflict with
NVDA. Preserve focus, selection, scroll, history and position through updates.
Dialogs retain title/content/actions, confirmation/cancel, initial focus, closure
and origin return. Suppress modal backgrounds. Keep refreshes local when possible.
Same-template native pages can rebind before the history index advances. Retain
the originating action/token/actual message in the existing bounded nativeReturn
intent, then preserve that cursor at confirmed forward arrival. Intermediate
header focus must not overwrite it. New input cancels the intent; expired or
non-forward observations cannot overwrite a newer cursor. Test actual entity
changes and exact source-action return with both native Back and Alt+[.
Native search query/opener metadata must reference an already registered unique
handle by Pointer; never allocate an alias only for metadata. On Close/Escape,
return only to the verified source query/visit/NewsItem, including after a linked
profile round trip. A fresh client can attach to an already-open native search.
A delayed table-commit follow-up belongs to its preceding action: never blur a
new loading or browsed dropdown at the same DOM id. Preserve its pending/owner
contract and defer the existing refresh; never replay the native open/selection.
Centralize shared presentation, localization, focus, dialogs and commands; separate
native extraction from HTML. Do not add redundant frameworks or screen-specific copies.


Compact axisless table line charts reuse a readonly text stop and original cells.
Read actual displayed point indices and native binding/layout readiness through
the existing across-frame row harvest. Expose only unlabelled line directions;
never publish underlying coordinates as ability, dates, units or percentages.
Do not let changing chart text replace the native name/position selection label.

## Native safety and verification

Unity calls run only on the main thread. Compare IL2CPP elements by Pointer, not
wrapper reference. Preserve original visibility rules; zero container geometry
alone is not a reason to prune children. FM27PanelCatalog derives actual document
layers and foreground from native collections/navigation ordering, not guessed ranks.
Classification/context caches for native elements must also key by Pointer:
generated native Equals/GetHashCode overloads do not provide managed dictionary
identity. Preserve provisional empty-text handling rather than caching an empty
native text verdict. See F143's actual wrapper/cache and Host cursor regressions.
PanelHistoryNode is a native value type: list reads box different copies, so its
Pointer is NOT entry identity. Retain its official PanelID/Identifier within the
actual history slot. Opening arguments can stay stale after local tab changes;
history restores the native option observed before the user left that exact entry,
using ButtonGroup.GetOptionValue/GetIndexForOptionValue and the original tab adapter.
Never rewrite native history or assume the opening argument is the latest choice.
An arriving body can have a native title but no confirmed history index. Wait for
the actual body header before another history dispatch; pending Back/Forward
chrome must not overwrite the remembered content cursor. New actual user input
cancels an undispatched request; a standalone modifier key is not a cursor choice.
FM27 message actions can replace the Inbox history node at the SAME index/count.
Extend the inherited virtual message history with actual captured native nodes;
never rewrite native history entries or indices. Reopen through the native
OpenPanel command with an operation-owned, bounded recording guard and rooted
transition callback. A call-only guard does not cover asynchronous opening.
Callbacks from older operations must not release newer guards. Native history
replay must finish its own guard before another reopen. Runtime Panel.Identifier
can differ from the retained history node Identifier; retain the node identity
within its slot and separately validate the actual foreground Pointer/binding.
Portal's highest navigation sort entry can be persistent OverviewTitleBar: use
the actual interactive content set when confirming a native history landing.
The companion must not consume a history focus return on an intermediate Inbox
while its own dispatched command is still restoring the verified message. Keep
same-index owner transitions and late exact-control focus repair; actual new
input cancels that handoff. A native history timeout returns an error, not success.
FM27 can also rewind to an already existing offer before the Inbox. Preserve the
captured native Inbox node and exact preceding PanelID/Identifier prefix, and attach the
message at the actual reused index. Only a validated native reading-pane action
arms replacement/reuse capture; ordinary message opening/history/navigation must
not turn another screen into its attachment. Explicit navigation cancels pending
capture; reactive modal changes retain its actual action context. Never write the
native history list/index or replay the offer action. Test the earlier-index case
explicitly, including both directions and exact origin focus.
The native action can renew the destination Identifier while reusing that slot.
Require the same destination PanelID and unchanged earlier visits, capture the
new destination Identifier and guard it afterward. Do not mistake the previous
visit Identifier for the result's identity; test both renewal and prefix refusal.
Passive negotiability/state reads must never open/hide a popup to obtain text.
Use the actual selected native field caption or its existing enum collection.
FM27 clause editors can restore their backend caption after Undo while keeping
SelectedPrimary/Secondary/LeftRightValue in a stale LOCAL UI cache. Reuse
NativeClauseSelection: canonical native clause + actual options, unique official
caption and matching PropertyValue identity. Read the canonical index without
mutation; synchronize only on explicit popup opening, only an unaliased node
with no data handler, using ForceUpdateValue WITHOUT UpdateHandler. Never write
an editor/provider business value, recreate its session, guess duplicate labels
or replay a selection to repair a cache. Validate raw native index as well as DOM,
dependent availability, actual Undo cleanliness and both possession phases.

Native transfer-status edit sessions can retain an earlier committed baseline
after successful external advice/menu changes. Compare actual selected menu data
(menuitemcheckbox), canonical editor records and reopening; form choose/Confirm
is a separate path. Advice-before-editor coverage supplements, never replaces,
the failing editor-before-advice regression. Never override HTML or replay a
business command to conceal this discrepancy (F115).
Contract-term value-named dropdowns must use TrackContractValue and the same
ContractTermsText composition in HTML and live values. Excluding them from value
tracking leaves late native Undo results stale when the table shape is unchanged.
Keep revision stamps, original native sources and native disabled semantics;
never replace the full value with an index-only state or a timed refresh.

Metadata 39: do not intercept OnPanelLoadedInternal; its original-call trampoline
still marshals Layer even when the postfix omits it. Use the rooted native
Panel-only OnPanelOpened event and unsubscribe on shutdown/reload.
Queue panel observations to the following Unity frame, after native opened
callbacks finish. Do not force CloseCurrentTutorial during panel construction;
keep the native tutorial readable and use its bound controls to dismiss it.
Before cursor/profile activation, apply PanelObservationPolicy with actual native
semantic layer mapping and navigation interactivity. Covered navigable/loading
panels must remain tracked for return; noninteractive presentation documents must
not replace cursor/history. Unknown actual native-interactive foregrounds stay
eligible. Do not solve empty background rescans by hiding content or guessing ranks.
Metadata 39 crash hazards: never read PanelLayerSettings.Layer.Name, receive Layer
in a Harmony Postfix, or use TryGetLayerInfoForPanel(..., out LayerInfo). Generated
string/value-type transport crashed natively, including Layer.op_Explicit. Use
GetDocumentHandles/GetLayersForDocument through the common catalog. Do not disguise
interop failures with offsets. Identify the actual crash stack; an isolated
Class::Init message does not establish a cause.

SIDropdown and FMSearchableCombobox are different native types: use actual widget
controllers, never unrelated pointer casts. SIRadioButton/SICheckBox have native
operations; do not assume standard Unity casts. See migration notes for native deltas.

Navigator entries can be proxy PanelIDs opening a different shared native panel.
Resolve the declared OpenPanelEventContext target and local-tab argument; preserve
the original tab adapter, actual first-arrival/selection checks and bounded
generation guards. Never equate a successful open dispatch or containing-panel UID
with the requested tab being selected, and never replay the native open to fix it.

Use PowerShell 7 and the SDK pinned by global.json. scripts/build.ps1 -GamePath
'<root>' builds the one production solution. scripts/test.ps1 runs pure tests.
Builds never deploy. scripts/install.ps1 uses a closed game, receipts and hashes.
Release defaults to FM27DeveloperTools=false: no evaluator/probe/reload routes or
DOM reporting; preserve /navigator/go, /describe, /speak and normal accessibility
operations. Debug retains the investigation tools. Player packaging is explicit via
scripts/package-player.ps1, with SDK-free installer/removal/diagnostics, exact native
and loader hashes and MVID/timestamp-independent conservative interop contracts.
Keep player logging receipts separate; restore original configuration only if its
installed hash still matches. The standalone companion targets .NET10 with pinned
self-contained runtime; do not change the BepInEx process runtime to match it.
scripts/reload.ps1 replaces only Plugin. Host/Navigation/Speech/Prism changes require
a restart. Keep the session token in Host across reload; never log it.
Stopping a core leaves no future dispatcher frame. Reject queued work atomically
with enqueue, wake its callers and release closures without executing commands.
Unmount closes only mod-owned popups through their existing lifecycle and clears
managed classification/command/value registries; byte-loaded retired assemblies
otherwise retain native adapters. Never reset game providers to simulate cleanup.
Loader restoration must stage runtime files separately from bundled plugins and
patchers. A development loader directory can contain an old diagnostic mod;
never reinstall it implicitly or overwrite independently owned installed mods.
Keep loader and production mod ownership in separate receipts.

Read complete bounded HTTP headers and all declared UTF-8 payload bytes before
route dispatch. Never execute a truncated request prefix or replay a native
command after an uncertain transport result. Keep protocol failures distinct
from native availability and pre-HTTP connection failures.
Persistent HTTP sessions must retain the next request's buffered bytes, exact
response byte lengths, HEAD semantics and per-request authorization. Keep idle,
request-count/read/write bounds and close owned sockets on shutdown. Production
command requests use POST; never introduce automatic native action retries.
Legacy GET compatibility is not permission to replay commands. Measure actual
connections and native/DOM results; reduced churn is not proof of a kernel cause.
See docs/TRANSPORT_STABILITY.md and its real-game evidence.

The embedded app.js is loaded when the companion page starts. A Plugin-only
reload does not replace JavaScript already running in an open client. Validate
frontend changes with a fresh sole UI client, then reopen only the game's owned
companion at handoff; preserve its game PID/path and do not launch duplicates.
Inventory computed roles/names and native types: innerText omits aria-labels,
and a native button-styled SIDropdown is an HTML combobox, not a missing button.
Inspect retained HTML before declaring an omission. Treat MCP isError as a failed
step before any dependent mutation; close test clients in finally, including
assertion failures, before starting another UI client or guarded SaveAs driver.
For companion coordination changes also run npm --prefix tests/companion run
test:unit. These production-core/message-view JavaScript tests use controlled
clocks, availability and DOM inputs and are unit evidence, never a substitute
for real-game checks. Native list tests must wait for actual current record/
command ownership, not treat a briefly filtered old window as settled data.
Native profile Back can rebuild a full Inbox with its search collapsed. Preserve
the exact NewsItem return context through intermediate bodies; restore the actual
native disclosure/query only within the verified explicit history continuation.
Do not overwrite another nonempty query, inject cached search-result HTML or
replay native business actions. Banner linked text may span JoinedTextItem parts
from one native source; retain their original guarded actions and pair native
captions through the shared label resolver with actual container identity.
Full form graphs can use streamed playerform/MatchRating100 records just like
the inherited five-pip reader. Reuse FormRatingsReader and preserve native game
order/axis captions; axis indices are not the plotted ratings. Never infer chart
values from pixels or present a realised list window as a complete series.

Validate DOM → event → transport → main-thread dispatcher → native command →
observed result → DOM. A changed token, nonempty HTML or dispatch success alone is
not proof. Check native value/destination, focus, apply/cancel, reopening, persistence
and language as applicable. Record differences and limits in English migration,
testing and known-issues docs. Distinguish static review, unit tests, live checks,
screenshots, axe and manual screen-reader checks. Never claim NVDA without testing
it or full career parity from compilation. Upstream docs describe FM26, not FM27 coverage.
Release regressions use actual native body-header indices and public control/
destination results. Never claim internal history counts, identities or shapes
from absent Debug probes or assertions that only compare null values.

## Preservation and portability

Keep Xbox PC and Steam inspection generic; do not assume fixed paths or binary
compatibility. Xbox may execute through WindowsApps despite an XboxGames install;
check package identity. Current validated builds are in docs/KNOWN_ISSUES.md.
After a native package update, inspect the new assembly/metadata pair and locally
regenerated interop. A matching required API may run without rebuilding merely
because the store/build label changed. Native adaptations must compile against
the actual regenerated interop. Unchanged permanent source can produce changed
Host binaries and still requires a cold receipt-aware installation. Qualification
deployment profiles must state their pending live coverage; never inherit the
previous native build's results. The latest user request permits compatible Steam
and Xbox variants without a per-store/build-number allowlist. Validate the actual
required managed API, x64/Unity family/metadata format, pinned loader and fresh
locally generated interop. Native reference hashes identify evidence; they are not
the sole acceptance criterion. Keep known mixed-pair refusal tests. A named native
activation wait is diagnostic evidence, not permission
to patch or bypass platform activation, authentication or licensing.
NativeBuildGuard runs before the non-inlined Host initialization method and must
verify the receipt-owned native-build.json and required-api.json for the installed
payload. Keep it managed; no Unity injection/hooks before pass. The shared
packaging/native-profiles.json records historical qualification and mixed pairs.
Missing/malformed/incompatible APIs, loader prerequisites or stale interop fail
closed with the existing companion's startup-error dialog. The pinned loader's
cache does not hash metadata: a metadata-only native-pair change requires explicit
inspection/regeneration. API compatibility is not live Steam/career qualification.
Protect original game files, saves, profiles, licensing, ACLs, security and other
mods. Do not reset, authenticate or decide privacy settings just for coverage.
Preserve installation receipts and hashes. Never commit proprietary binaries,
assets, generated interop, dumps, credentials, saves, receipts or local artifacts.
Preserve GPL attribution and BepInEx, Prism, Idiomorph, mcs, WebView2 and .NET notices.
