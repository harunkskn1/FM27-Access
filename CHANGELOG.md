# Changelog

All notable changes to FM27 Access will be documented in this file.

The project follows [Semantic Versioning](https://semver.org/spec/v2.0.0.html)
and the [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format.
Version 0.1.0 is the first public release.

## 0.2.27

- Add Turkish played and upcoming fixture headings to the calendar schedule.
- Hide the live-match Match Controller toggle and the pre-match player-name column button from Companion navigation.
- Extend player-row Actions to all squad reports and remove monthly attribute-change cells from player profiles.
- Avoid the immediate outgoing squad refresh when confirming team selection; keep native screen updates and a bounded fallback.

## 0.2.26

- Add a player-specific Actions button to the first-team squad and player database lists using the existing native menu.
- Notify Companion of navigation before reading outgoing values and avoid overlapping a navigation refresh with its follow-up.

## 0.2.25

- Read each player search attribute checkbox by its own localized name while preserving category headings and checked state.

## 0.2.24

- Improve Turkish Companion captions, training report labels and live condition announcements.
- Suppress repeated training option group announcements and slight regression labels in attribute readouts.

## 0.2.23

- Synchronize the training category and session selection with the game before confirming, and open the picker directly from the keyboard.
- Use the same version reader for local packaging and publishing, and check for GitHub version conflicts before pushing.

## 0.2.22

- Improve Companion focus and current session announcements in native training selectors, including the game's responsibility dialog.
- Use full training dates, Turkish calendar controls and impact headings, and expose session details as headings and tables.

## [Unreleased]

## [0.2.21]

- Expose training sessions and weekly focus as keyboard-operated selections with their native game dialogs.

## [0.2.20]

- Show only the latest play-by-play line in the Companion live region.

## [0.2.19]

- Restore the player action menu and live details across the in-match squad layouts.

## [0.2.18]

- Align table headers and totals with the game's data columns in Companion.
- Restore player menus and live player details in the compact match squad.

## [0.2.17]

- Restore Steam Football Manager 27.2.0 compatibility for the FM27 Access 0.2.13 baseline.

## [0.2.13]

- Explain how to open standings and detailed statistics from the competition overview.
- Present competition leaders as tables and spell out Turkish standings column headings while retaining the game's filters, sorting and team actions.
- Remove the redundant competition title and decorative continent image from the overview.

## [0.2.12]

- Show live condition and available match events on the starting lineup's player buttons.
- Apply the saved Companion theme on the waiting screen and remove the theme button. Alt+Shift+D still switches themes.
- Speak match readouts in Turkish when Football Manager is set to Turkish.
- Clarify the Turkish labels for joining an online draft and adding a player to the draft.

## [0.2.11]

- Read focused match player details through the same live squad bindings as the condition shortcut.

## [0.2.10]

- Include live player condition, goals, assists and cards in Companion match player names when the game supplies those values.

## [0.2.9]

- Announce live match commentary as ordered additions to the Companion live region.

## [0.2.8]

- Restore the match behavior from 0.2.5 while keeping its Companion accessibility improvements.

## [0.2.5]

- Add a persistent dark theme to the Companion with an accessible toggle and keyboard shortcut.
- Improve headings and controls on the Shuffle Draft home, lobby, and club creation screens.
- Keep message opening responsive and avoid duplicate inbox refreshes.

## [0.2.4]

- Check sooner for newly opened inbox messages and avoid refreshing the inbox twice after closing a message.
- Expose the Draft Create a Club screen's native logo, kit styles, colours, and shuffle controls in Companion.
- Keep the screen usable when an optional native button caption cannot be read.

## [0.2.3]

- Read the current message identity from the same visible pane as its contents
  when changing messages after closing the previous one.

## [0.2.2]

- Give the Inbox time to finish binding the selected message after the first
  Enter or Space press, including during slow game frames.

## [0.2.1]

- Established the independent update channel. Download Installer 1.0.5 once to
  receive releases from the new repository. Existing mod installations can be
  updated through the usual installer flow.
- Prepared the first independent Steam package from a locally verified game and
  reference set.

## [0.2.0] - 2026-11-20

### Game compatibility

- Restored startup after the latest Steam update to Football Manager 27.
- Compatible game updates are less likely to require a new mod version. Larger
  changes to the game can still require an update to FM27 Access.

### Creating a career

- Club choices work again in Quick Start. The unemployment option uses the
  game's language, and decorative background images no longer interrupt reading.
- The setup summary makes the chosen club, starting date and player count easier
  to read. League choices identify the nation and men's or women's competition,
  while keeping the game's division counts and playable/view-only descriptions.
- The biography button for adding another favourite club has a clear name in
  the game's language, without a repeated label underneath.
- Before starting the career, club information is organized into headings and
  lists. Board and supporter expectations, kits, facilities, cup competitions
  and rivals can be read item by item instead of as continuous text.

Use **Check for updates** in the installer to select version 0.2.0. Close the
game and Companion before updating. Your saves and settings are kept.

## [0.1.1] - 2026-11-15

### Faster screens and steadier table selection

- Adapt DnDeezNuts's FM26 Access 0.2.17 improvements. In the measured FC Porto
  men's checkpoint, repeated screen loads were about 9% faster for Squad, 15%
  for Tactics and 12% for Player Database; results depend on the screen/machine.
- Rapid player-checkbox presses retain the intended selections, including when
  a table refresh is in progress. A stale response no longer unticks a choice.
- Multi-page tables offer **Select all on page**, alongside the existing full
  list selection and clear actions.

### Xbox/Microsoft Store compatibility and installer 1.0.4

- Correct the false incompatible-game rejection on Xbox/Microsoft Store while
  retaining checks for the game functions the mod needs.
- One installer chooses the appropriate loader name for Xbox/Microsoft Store
  and other stores, keeps one proxy only and preserves owned-file migration and
  rollback. Update both the installer and the mod to receive the complete fix.
- The full manual retains all content in all twenty languages, including the
  same new update instructions. Saves, bookmarks and settings remain in place.

Steam has scoped live evidence; the Xbox correction is checked against the
preserved real 0.9.2435.0 compiler/API inputs and installer cases. A fresh Xbox
launch is still pending. See [testing](docs/TESTING.md) for exact evidence.

## [0.1.0] - 2026-11-15

The entries below summarize implemented work supported by the source and
development records. In-game checks cover specific scenarios; they do not
establish complete career, match or screen reader compatibility. See the
[testing record](docs/TESTING.md) and [known issues](docs/KNOWN_ISSUES.md).

The packages were refreshed for Steam on the same date, at the maintainer's
explicit request, without changing the mod version. Exact source/build and
download verification are recorded in [distribution](docs/DISTRIBUTION.md).

### Complete guide in all twenty languages

The full manual and installer 1.0.3 were published on the same date, preserving
the existing mod package and version.

- All twenty languages now contain the complete beginner manual, with the same
  paragraphs, steps, shortcuts and references. Previously shorter translations
  have been expanded to match the English and Portuguese editions.
- The guide build refuses missing content or translations based on an older
  source revision. Installer 1.0.3 includes the complete offline manual.

### Installer and manual refresh

Installer engine 1.0.2 and the revised manual were published independently on
the same date. The mod package, its source archive and its 0.1.0 tag are unchanged.

- The installer checks for its own updates when it opens and asks before
  downloading and restarting. The prompt shows the current and available versions.
- An installed mod now has one Repair action when its version is selected.
- Version notes are displayed as readable text with paragraphs and bullets,
  without Markdown punctuation. Public notes describe changes for players.
- Expanded beginner guidance in English and Portuguese covers the first day,
  delegation, players, tactics, training, deals, finances and the first match.
  Official FM27 feature references explain what is new without promising
  accessibility coverage for untested modes.
- All twenty editions clarify that Xbox game files belong inside Content,
  distinguish currently tested stores and explain installer startup updates.
- The offline manual has a new light/dark layout, contents, skip link, visible
  keyboard focus, mobile reflow, high-contrast support and print styling.

### Added

- Universal native Windows installer with independent engine versioning, public
  GitHub version discovery, per-game receipts, package integrity checks, safe
  cancellation/rollback, repair, removal and a separate installer update path.
- Complete distribution packaging with the pinned IL2CPP x64 BepInEx runtime,
  production console-off defaults, manifests, checksums and corresponding source.
- Full GitHub-hosted compilation using private, pinned compiler references;
  developer builds detect game/reference updates, and maintainer builds can
  refresh the private input and public pin automatically. Releases promote approved artifacts
  without depending on the developer's computer.
- Twenty installer language resource sets and a self-contained multilingual HTML
  guide with offline fallback and independent documentation updates.
- Player-oriented setup and gameplay instructions adapted from the public FM26
  manual: screen-reader setup, Enter-to-confirm lists, searchable navigation,
  table columns, bookmarks, career setup and separate match shortcut tables.
- Installer messages and error explanations are available as read-only multiline
  fields in the Tab sequence. Standard Windows dialogs confirm completed installs,
  updates, repairs and removal, with the result retained for later reading.
- GitHub validation and selected-build publication workflows, with run/commit
  verification and a required-reviewer environment gate before release publication.

- Initial FM27 adaptation of FM26 Access 0.2.16, retaining its accessible Companion
  Web interface, speech pipeline, keyboard navigation and table paging.
- Accessible presentation of FM27's Portal, including messages, agenda,
  standings, native categories, read state and unread updates.
- FM27 readers for squad status, injury reasons and histories, player attributes,
  form, ability and potential, with contextual player and club actions.
- Native tactical-effectiveness factors, role information and modern team
  instruction tables, retaining the game's own action and possession context.
- Adaptations for career setup, coach biography, guided tutorials, database
  selection and custom database controls using the existing form patterns.
- Weekly training calendar tables, native plan categories, projected impacts
  and contextual popup controls.
- Public project overview, contribution guidance, credits and ongoing repository
  and changelog maintenance rules.

### Changed

- Adapted native FM27 layers, labels, searchable choices, shortcut capture,
  colour controls and form tables while retaining FM26 interaction patterns.
- Preserved separate possession-phase tactic pitches, native player and position
  pickers, player instructions and role details. Panoramic keeps FM26's existing
  presentation.
- Restored message purpose, topics and important people as separate native-backed
  sections and lists. Message prose stays readonly while useful person links
  remain in the appropriate lists and tables.
- Consolidated redundant entity artwork and captions only where the same native
  identity and action are demonstrated, preserving distinct destinations.
- Kept informative headings separate from action buttons and retained complete
  labels and on-demand descriptions.
- Restored the original five-project solution and permanent Host/reloadable
  Plugin architecture, with the Companion application built separately.
- Made Release the default, with developer tools requiring explicit Debug opt-in.
  Production builds omit developer endpoints, recordings, startup self-tests and
  symbols; the Companion disables WebView developer tools.
- Preserved existing build and receipt-aware deployment tooling for development,
  with separate loader and logging ownership, alongside the universal player installer.
- Consolidated maintained documentation in English while preserving official
  game localization, original legal notices and attributed FM26 references.

### Fixed

- Steam startup uses Doorstop's supported `version.dll` proxy, preserving the
  exact pinned loader bytes while leaving native WinHTTP to Windows. The installer
  repairs the existing 0.1.0 installation by retiring only its unchanged, owned
  old proxy; shared or modified files are preserved and conflicting proxies refused.
- Complete packages require installer engine 1.0.1 for that receipt-aware repair.
  The mod remains 0.1.0; compiler references and build examples follow Steam.
- Release packaging correctly reads GitHub release arrays and full catalog
  pages, reusing the validated installer engine when its version is unchanged.
- Opening the installer no longer announces automatic discovery/status updates
  or restores focus a second time. Messages remain available in the Tab sequence.

- Automatic arrivals no longer speak internal panel identifiers when a native
  title has not bound yet. Actual short titles and explicit reading remain.
- Late native confirmation callbacks now update ordinary buttons automatically
  through the existing bounded screen-settling mechanism.
- Restored team-talk player and reaction rows by retaining their actual native
  references instead of interpreting them as set-piece taker records.
- Corrected match-preference labels and fullscreen selection, removed redundant
  decorative glyphs, and preserved the native controls and saved settings.
- Removed a synthetic heading from the half-time command ribbon and an extra
  landmark from match-statistics overlays, preserving native content and controls.
- Corrected the pre-match FM Menu name and duplicated team-selection headings
  and substitutes strips while retaining table player-selection commands.
- Repaired message opening, body replacement and history races, retaining actual
  message identity, stale-command refusal and contextual focus return.
- Restored the empty-inbox presentation while allowing late-arriving rows to
  recover automatically; message filters retain native selection state.
- Prevented covered background screens from being presented or focused while
  native overlays are opening or replacing one another.
- Corrected Global Search dismissal and native Back handling, preserving genuine
  history errors and exact origin focus.
- Preserved World-menu origin through hierarchical navigation and native Back,
  and identified Site pages from their actual bound entity headers.
- Retained native-disabled dropdown options through virtualized continuations
  and rechecked realized option identity and availability before commands.
- Restored squad position values and contextual column labels, native fractional
  percentages, late summary values and selected-state updates.
- Preserved full calendar events, native fixture and player associations, and
  late-loading overview content without creating duplicate commands.
- Recovered initial Companion loading errors through the existing live-update
  shell, with contextual error feedback if recovery is unavailable.
- Hardened local HTTP framing, request authorization and shutdown handling while
  avoiding automatic replay of game commands. The historical connection timeout
  remains unresolved.

[Unreleased]: https://github.com/leoguimaoficial/Football-Manager-2027-Access/commits/main
