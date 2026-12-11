# Offline Flexural website review generator

Supported caller of MainWindow.BuildFlexuralWebsiteReviewPreviewHtml. This diagnostic tool generates a local reviewer website from an existing `3DPIceland-Automatic-*.bak` SQLite backup. It never opens or copies the active owner database. It clones the validated backup into an explicitly guarded disposable profile, includes the latest nondevelopment Flexural measurements with truthful draft provenance and the public numeric allowlist, and leaves all approval flags unchanged. Production/FTPS/updates are blocked. There are no new controls in the measurement table.

Build with isolated ArtifactsPath, then invoke the executable with two absolute arguments: backup path and new local output folder. `--verify` runs pure export and renderer contracts. The generated `index-test.html` uses hidden preview metadata; open it manually for visual review. Do not upload its draft measurements. Normal Website Export Preview and Production retain approved-only policy. Use this tool only for local preview review, not as a production publishing source.

Ownership/removal: this is retained offline-review tooling, not a replacement desktop workflow or hidden Details surface. Retire the tool and its explicitly guarded MainWindow preview entry point together if a supported native isolated backup-review workflow replaces it. Tests protect local/prod separation and source immutability. No schema, seed or owner database mutation is required.

Ordinary Generate Preview uses active saved app data. This diagnostic tool remains owned by isolated backup-based regression/acceptance; it now calls the same native snapshot pipeline and does not maintain a second JSON projection implementation.

Coverage parity: every generated backup preview also emits coverage-comparison.json. It compares each active Materials row status against the shared summary and generated DATA status, separates Regular and Flexible totals, requires matching material scope and verifies the visible Manufacturer complete-engineering-summary count. A mismatch fails generation. This diagnostic is read-only against the original backup and does not inspect the active owner database.
