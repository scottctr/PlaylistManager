Project Requirements Document (PRD) — Rockbox Playlist & Tag Manager

1. Overview
Goal: A local-first Blazor Hybrid (WPF + WebView2) .NET 8 app that lets a user browse a music library, create/edit M3U8 playlists that work on a Rockbox iPod, and (in later phases) inspect/edit tags, enrich metadata from online sources, and track laptop↔iPod sync.

Principles

- Offline-first; zero internet required until user opts into online lookups.

- Xcopy deployable; no installer, self-contained publish.

- Source-of-truth is the laptop; iPod mirrors the same folder/layout.

Non-Goals (v1–v2)

- No continuous background sync to device.

- No cloud storage; local-only DB and files.

- No automatic “Genius” ML in MVP; manual selection and rule-based later.

2. Personas & Use Cases

Primary user: Laptop owner managing a Rockbox iPod (teen/end user).

Core use cases

- Browse folders & files → add selected items to a new or existing playlist.

- Persist playlists → load, view, edit, reorder, save to disk as .m3u8.

- Inspect & edit tags (manual) → view all metadata; edit common fields; embed album art with size control (default 300×300).

- Enrich metadata (on demand) → fetch missing fields from online sources; preview diffs; versioned writes with rollback.

- Track sync state → mark files that changed on the laptop and need copying to the iPod; mark as “synced” when copied.

3. Scope & Milestones

Milestone 1 — Browse & Append (MVP)

- Folder root selection (one or more roots).

- Folder tree + file grid (multi-select).

- Add to playlist flow:

  - Choose Existing (dropdown) or Create new (textbox).

  - Append-only: selected items added to bottom of the playlist immediately.

  - Writes playlist to DB and .m3u8 (UTF-8, relative paths).

- Minimal library scan (path, size, modified time).

Milestone 2 — Show & Reorder Before Save

- When adding to an existing playlist:

  - Open Playlist Editor showing current songs + newly added ones.

  - Allow reorder (drag/drop or up/down buttons).

  - Save updates DB and .m3u8.

- Playlist management page (list, open, rename, delete, export path).

Milestone 3 — Metadata View & Manual Edit

- File details pane (all tags shown).

- Edit common fields: Title, Artist, Album, AlbumArtist, Track#, Disc#, Year, Genre, Comment.

- Write-through to file (TagLib#) and DB.

- Album art: embed/replace with 300×300 default, “Highest” option to keep original size.

- Any edit sets NeedsSyncToIpod = true.

Milestone 4 — Online Lookup + Versioning & Rollback

- Toggle to enable online providers: MusicBrainz (AcoustID), Discogs; optional Spotify (audio features).

- “Find metadata” on a selected file:

  - Preview existing vs incoming by field with checkboxes.

  - On apply: write tags, record TagVersion snapshot, mark NeedsSync.

- History & rollback per file (restore any snapshot).

Milestone 5 — iPod Sync Tracking

- “Needs Sync” view (changed since last sync).

- Mark-as-synced action (manual copy outside the app or optional in-app copy).

- Optional integrity check (size/mtime fast path; optional SHA-1).

4. Functional Requirements

4.1 Library & Files

- User adds one or more library roots.

- App recursively indexes supported audio formats: .mp3, .flac, .m4a/.mp4, .ogg, .wma, .aiff/.aif.

- Store: FullPath, RelPathFromRoot, SizeBytes, ModifiedUtc. Tags may be null until read.

4.2 Playlists (DB + Filesystem)

- Create, read, update, delete playlists.

- On disk, use M3U8 with POSIX-style relative paths (forward slashes).

- Preserve item order; reorderable in UI (from Milestone 2).

- Safe save: write temp file then replace to avoid partial writes.

4.3 Tag Editing & Versioning

- Read/write tags via TagLib#.

- Album art processing via ImageSharp (resize, format detection).

- On any write:

  - Update file and DB row.

  - Create version snapshot (JSON payload of fields).

  - Set NeedsSyncToIpod = 1.

4.4 Online Lookup (opt-in)

- Provider results are advisory; user picks fields to apply.

- Record TagVersion.Source (“Manual”, “MusicBrainz”, “Discogs”, “Spotify”).

- Respect rate limits (simple exponential backoff; user-configurable).

4.5 Sync Tracking

- “Needs Sync” list based on last edit timestamp vs last sync event.

- Mark-as-synced records a SyncEvent row.

- Optional “copy to device” action if user supplies mount path.

5. Non-Functional Requirements

- Platform: Windows 10/11.

- Runtime: .NET 8 LTS.

- App model: Blazor Hybrid (WPF host + WebView2).

- Performance: Initial scan of 50k files completes within a few minutes (no tag reads in fast scan).

- Resilience: All write operations are transactional; playlist writes are atomic.

- Privacy: No network calls unless user enables online providers.

- Accessibility: Keyboard navigation for grids and dialogs; high-contrast friendly styling.

- Localization: English-only initial; strings centralized for future i18n.

6. Tech Stack & Dependencies

- UI: Blazor Hybrid (WPF host), .NET 8.

- DB: SQLite (System.Data.SQLite or Microsoft.Data.Sqlite) + Dapper.

- Tags: TagLib# (read/write).

- Images: SixLabors.ImageSharp (resize/encode).

- Hashing: System.Security.Cryptography (SHA-1 optional).

- Packaging: dotnet publish -r win-x64 --self-contained true /p:PublishSingleFile=true.

7. Data Model (SQLite)

```sql
CREATE TABLE LibraryFile (
  Id                INTEGER PRIMARY KEY,
  FullPath          TEXT NOT NULL UNIQUE,
  RelPathFromRoot   TEXT NOT NULL,
  RootKey           TEXT NOT NULL,
  SizeBytes         INTEGER NOT NULL,
  ModifiedUtc       TEXT NOT NULL,
  HashSha1          TEXT,

  -- Tags (nullable until read)
  Tag_Artist        TEXT,
  Tag_Album         TEXT,
  Tag_AlbumArtist   TEXT,
  Tag_Title         TEXT,
  Tag_TrackNo       INTEGER,
  Tag_TrackTotal    INTEGER,
  Tag_DiscNo        INTEGER,
  Tag_DiscTotal     INTEGER,
  Tag_Year          INTEGER,
  Tag_Genre         TEXT,
  Tag_DurationSec   INTEGER,
  Tag_Bpm           REAL,
  Tag_Key           TEXT,

  Art_Embedded      INTEGER NOT NULL DEFAULT 0,
  Art_LastSizePx    INTEGER,
  LastTagUpdateUtc  TEXT,
  NeedsSyncToIpod   INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE Playlist (
  Id           INTEGER PRIMARY KEY,
  Name         TEXT NOT NULL,
  FileName     TEXT NOT NULL,  -- e.g., "Grunge.m3u8"
  CreatedUtc   TEXT NOT NULL,
  ModifiedUtc  TEXT NOT NULL
);

CREATE TABLE PlaylistItem (
  Id            INTEGER PRIMARY KEY,
  PlaylistId    INTEGER NOT NULL REFERENCES Playlist(Id) ON DELETE CASCADE,
  LibraryFileId INTEGER NOT NULL REFERENCES LibraryFile(Id),
  Ordinal       INTEGER NOT NULL
);

CREATE TABLE TagVersion (
  Id            INTEGER PRIMARY KEY,
  LibraryFileId INTEGER NOT NULL REFERENCES LibraryFile(Id),
  SavedUtc      TEXT NOT NULL,
  Source        TEXT NOT NULL,    -- Manual, MusicBrainz, Discogs, Spotify
  PayloadJson   TEXT NOT NULL
);

CREATE TABLE SyncEvent (
  Id            INTEGER PRIMARY KEY,
  LibraryFileId INTEGER NOT NULL REFERENCES LibraryFile(Id),
  SyncedUtc     TEXT NOT NULL,
  Method        TEXT NOT NULL     -- ManualCopy, AppCopy
);

CREATE TABLE AppSetting (
  Key   TEXT PRIMARY KEY,
  Value TEXT NOT NULL
);
```

TagVersion.PayloadJson schema (logical)

```json
{
  "artist": "string|null",
  "album": "string|null",
  "albumArtist": "string|null",
  "title": "string|null",
  "trackNo": 7,
  "trackTotal": 12,
  "discNo": 1,
  "discTotal": 1,
  "year": 1992,
  "genre": "Grunge",
  "durationSec": 309,
  "bpm": 72.0,
  "key": "D minor",
  "art": { "embedded": true, "sizePx": 300 }
}
```

8. Core Services (Dapper-first)

ILibraryScanner

- ScanRoots() → upsert LibraryFile with path/size/mtime.

- Optional ComputeHash(LibraryFileId) (lazy, background).

ITagService (TagLib#)

- ReadTags(fullPath) → TagDto

- WriteTags(fullPath, TagDto, artBytes?, targetSizePx?)

- UpsertDb(LibraryFileId, TagDto, artInfo?, nowUtc)

- SnapshotVersion(LibraryFileId, source, TagDto)

IPlaylistService

- Create(name) → playlist id

- Append(playlistId, fileIds[]) (M1)

- Get(playlistId); SetOrder(playlistId, itemIdsInOrder) (M2)

- WriteM3u8(playlistId, baseRoot) (atomic replace)

IMetadataLookupService (M4, opt-in)

- FindCandidates(LibraryFileId) → [ProviderResult]

- ApplySelection(LibraryFileId, SelectedFields) → write, snapshot, mark NeedsSync.

ISyncTracker

- ListNeedsSync()

- MarkSynced(LibraryFileId, method, utc)

IImageService

- ResizeToMaxSquare(bytes, maxPx) → bytes

- ProbeEmbeddedArt(fullPath) → { exists, sizePx }

9. UI Flows

Add to Playlist (M1)

- User selects files/folder.

- Click Add to playlist.

Dialog:

- Existing (dropdown) or Create new (textbox).

- Append to bottom (no reordering).

- Save DB + write .m3u8.

Add to Existing (M2)

- Same start.

- After selection, open Playlist Editor with current items + new ones at end.

- User reorders; Save updates DB + .m3u8.

File Details & Edit (M3)

- Select file → details pane shows all tags.

- Edit fields → Save writes to file + DB, snapshots version, marks NeedsSync.

- Album art: choose image, size dropdown 300×300 (default) | Highest.

Online Lookup (M4)

- Click Find metadata (if enabled).

- Candidate list; pick one → field-by-field diff with checkboxes.

- Apply → write tags, snapshot, NeedsSync.

Sync View (M5)

- “Needs Sync” grid (changed since last sync).

- User copies files externally.

- Mark-as-synced (or app copies); record SyncEvent.

10. M3U8 Writing Rules

- File encoding: UTF-8 without BOM.

- Paths: relative from playlist location; forward slashes.

- One path per line; no #EXTINF in MVP (optional later).

- Atomic write: write to temp + replace.

11. Settings

- Library roots (list).

- Default playlist output folder.

- Path mode (Relative/Absolute — default Relative).

- Line endings (LF default).

- Album art size default: 300×300; option Highest.

- Online lookup toggles + API keys (stored locally, user-provided).

12. Deployment

- dotnet publish self-contained single file (win-x64).

- Include readme: WebView2 requirement & offline installer link.

- App stores DB in %LOCALAPPDATA%\RockboxPlaylists\data.db by default (configurable).

13. Telemetry & Logging (local only)

- Local rolling logs (Serilog or built-in logging) for errors and file I/O ops.

- No external telemetry.

14. Risks & Mitigations

- Tag corruption risk → Use TagLib#, snapshot pre/post; atomic writes.

- Large libraries → Two-pass scan (fast FS pass; lazy tag reads).

- WebView2 missing → Document runtime; detect at startup with clear UX.

- Online API rate limits → Backoff + caching of provider responses.

15. Acceptance Criteria (per milestone)

- M1: Can select files/folders and append to new/existing playlist. Playlist saved to DB and written to .m3u8 with relative paths. Reopen app → playlist persists and can be re-written unchanged.

- M2: When adding to existing playlist, user sees the current items and can reorder before saving. Drag/drop (or up/down) changes order; save reflects in DB + file.

- M3: Selecting a file shows all common tags; editing and saving updates file & DB. Album art embedding respects 300×300 default (and Highest when chosen). Any change marks file as NeedsSync.

- M4: Online lookup returns candidates; user can apply selected fields only. Each commit creates a new TagVersion; user can rollback to any snapshot.

- M5: “Needs Sync” view lists changed files; user can mark as synced. Sync events are recorded and remove items from Needs Sync list.

16. Test Plan (high level)

- Unit: Playlist writer (path calc, atomic write), TagDto ↔ TagLib#, DB CRUD (Dapper).

- Integration: End-to-end add→save→reopen; tag edit → file check with third-party tag reader.

- Perf: Scan with 50k mock entries; ensure UI remains responsive.

- UX: Keyboard-only flows for add/edit/reorder; high-contrast check.

- Regression: Rollback restores exact previous tags; M3U8 path validity on mirrored folder trees.

17. Future Enhancements (post-M5)

- Smart/Genius-like playlists (seed + similarity on BPM/genre/key/era).

- ReplayGain/BPM/key analysis (local, e.g., Essentia) to avoid cloud dependency.

- #EXTINF support in playlists (durations, titles).

- Bulk operations (batch edit, find/replace).

- Multi-device profiles with per-device art sizing rules.

18. Suggested Repo Layout

```bash
/src
  /App.Host.Wpf            # WPF host (Hybrid)
  /App.UI                  # Razor components, pages
  /App.Core                # Services, models, DTOs, business logic
  /App.Data                # Dapper repositories, migrations, SQL
  /App.Imaging             # ImageSharp helpers
/tests
  /Core.Tests
  /Data.Tests
  /Integration.Tests
```

19. Initial Backlog (2–3 sprints)

- Sprint 1 (M1 core)

  - Project scaffolding (Hybrid host + UI shell).

  - SQLite + Dapper bootstrap; schema migration script.

  - Library scan (fast pass); folder tree + file grid.

  - Create playlist; add-to-playlist (existing/new); append-only; write .m3u8.

- Sprint 2 (M2 + part of M3)

  - Playlist list/detail pages; Playlist Editor with reorder-before-save.

  - File details pane (read-only tags); then enable edit + save for common fields.

  - Album art embed (300×300 default).

- Sprint 3 (complete M3)

  - Version snapshots on every write; NeedsSync flag.

  - “Needs Sync” page basics (list/mark).

- Sprint 4 (M4/M5)

  - Online provider toggles, lookup preview, selective apply, rollback.

  - Sync events + optional device copy helper.

20. Prompts/Guidance for Agentic AI Tools

- Style: “Local-first Blazor Hybrid app on .NET 8 using Dapper and TagLib#; keep dependencies minimal and offline-ready.”

- Focus: “Generate Dapper repositories and Razor components for Milestone 1; ensure M3U8 writing is atomic and uses relative POSIX paths from playlist folder.”

- Constraints: “Do not add EF Core; do not require internet; prefer simple services with clear interfaces.”

- Artifacts requested:

  - SQL migration scripts for tables above.

  - IPlaylistService + LibraryScanner implementations with tests.

  - Razor components: LibraryBrowser.razor, AddToPlaylistDialog.razor, PlaylistEditorDialog.razor.

  - Utility: M3u8Writer with unit tests for path normalization.