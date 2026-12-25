# FM27 Access maintainer instructions

## Workflow

- Edit and commit locally in `.tools/independent-source`. Reply in Turkish with keyboard-accessible instructions. Keep project documentation in English, legal notices verbatim and game captions in the selected game language.
- Investigate the cause and keep edits scoped. Preserve working features and NVDA/JAWS behavior. Distinguish static, automated, live and screen-reader verification. The user performs manual NVDA checks.
- For release-bound development and fixes, check `Directory.Build.props` and tags and releases in `harunkskn1/FM27-Access`. Use the next unused version, update `CHANGELOG.md` and report the version. Keep README download links aligned with published assets.
- The user runs `scripts/Yerel-Derle.ps1`, `Yerel-Test.ps1`, `Yerel-Paketle.ps1` and `Yerel-Yayinla.ps1`. Run these steps or change the remote only with explicit authorization. Keep build and test separate. Publishing uses the bundled Node executable by absolute path. Use PowerShell 7 and the SDK in `global.json`.
- Protect the installed game, saves, backups, settings, receipts, ACLs and other mods. Get explicit authorization before modifying the installation or saves. Keep credentials, game assets, proprietary binaries, interop, dumps and local artifacts out of Git and releases. Preserve GPL, original attribution, dependency notices and the exact licensed Prism redistributable exception. Avoid previous maintainers' private infrastructure.

## Accessibility and game integration

- Start with [docs/README.md](docs/README.md), the UI and migration guides linked there, and `.agents/skills/fm26-ui-parity/SKILL.md` for interface work. Reuse proven FM26 patterns. FM27's native data, captions, state and commands are authoritative.
- Keep WebView2, semantic HTML, keyboard focus and native interaction. Preserve tables, heading structure, contextual labels, control states and selection. Keep interactive controls outside headings. Omit decorative duplication only. Preserve actual availability, native results and focus on return.
- Inspect the actual game and Companion. Protect unsaved state and use one owned Companion. Reload only what is necessary. Plugin reload alone leaves existing JavaScript in memory. Permanent Host/Navigation/Speech/Prism changes require a cold, receipt-aware installation.
- Before live-match changes, read `DEVELOPMENT_STATUS.md` in the workspace root. Keep automatic commentary, pacing, audio and focused player information separate. Use native player bindings for name, rating, body language and real live statistics. Omit absent statistics.
- The canonical English manual and all 20 translations must match in content, order, links and shortcuts. Update them together and preserve the guide contract.

## Native safety

- Keep Unity calls on its main thread. Use native Pointer identity for IL2CPP objects and actual record identity for recycled rows. Revalidate ownership, visibility, readiness and identity before dispatch. Preserve history/focus, provisional content recovery, SSE/value revisions and transport authorization. Reject stale or uncertain commands without replaying them.
- Keep native compatibility, required API, loader, production, installer and package integrity guards. Validate real assembly/metadata pairs and fresh interop. Use receipts and hashes, preserve failure behavior and keep developer routes and recording out of Release.
- For subsystem-specific invariants and past verification, consult the technical record preserved in Git with `git show a83acf6cc5cac82f54be01113993c0510baa2ec3:AGENTS.md`. Historical experiments and permissions are references.
