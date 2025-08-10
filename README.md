Rockbox Playlist & Tag Manager is a local-first .NET 8 Blazor Hybrid app to browse a laptop music library, create and edit Rockbox-compatible M3U8 playlists, and inspect/edit track metadata with optional online enrichment and versioned rollbacks.
The app is offline-first and Xcopy-deployable so playlists and tags are authored on the laptop and mirrored to a Rockbox iPod.
The full project requirements, data model, and initial backlog are in [`PRD.md`](PRD.md:1); the initial todo/backlog is in section 19 of the PRD.
Next step: Scaffold projects for Milestone 1 (host + UI shell, SQLite/Dapper bootstrap, library scan, playlist writer) and follow the existing backlog.
To review the PRD open [`PRD.md`](PRD.md:1) and, when approved, confirm to proceed with scaffolding the projects.