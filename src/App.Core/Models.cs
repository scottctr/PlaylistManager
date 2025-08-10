using System;

namespace App.Core
{
    public class LibraryFile
    {
        public long Id { get; set; }
        public string FullPath { get; set; } = string.Empty;
        public string RelPathFromRoot { get; set; } = string.Empty;
        public string RootKey { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public DateTime ModifiedUtc { get; set; }
        public string? HashSha1 { get; set; }

        // Tags
        public string? Tag_Artist { get; set; }
        public string? Tag_Album { get; set; }
        public string? Tag_AlbumArtist { get; set; }
        public string? Tag_Title { get; set; }
        public int? Tag_TrackNo { get; set; }
        public int? Tag_TrackTotal { get; set; }
        public int? Tag_DiscNo { get; set; }
        public int? Tag_DiscTotal { get; set; }
        public int? Tag_Year { get; set; }
        public string? Tag_Genre { get; set; }
        public int? Tag_DurationSec { get; set; }
        public double? Tag_Bpm { get; set; }
        public string? Tag_Key { get; set; }

        public bool Art_Embedded { get; set; }
        public int? Art_LastSizePx { get; set; }
        public DateTime? LastTagUpdateUtc { get; set; }
        public bool NeedsSyncToIpod { get; set; }
    }

    public class Playlist
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public DateTime CreatedUtc { get; set; }
        public DateTime ModifiedUtc { get; set; }
    }

    public class PlaylistItem
    {
        public long Id { get; set; }
        public long PlaylistId { get; set; }
        public long LibraryFileId { get; set; }
        public int Ordinal { get; set; }
    }

    public class TagVersion
    {
        public long Id { get; set; }
        public long LibraryFileId { get; set; }
        public DateTime SavedUtc { get; set; }
        public string Source { get; set; } = string.Empty; // Manual, MusicBrainz, Discogs, Spotify
        public string PayloadJson { get; set; } = string.Empty;
    }

    public class SyncEvent
    {
        public long Id { get; set; }
        public long LibraryFileId { get; set; }
        public DateTime SyncedUtc { get; set; }
        public string Method { get; set; } = string.Empty; // ManualCopy, AppCopy
    }

    public class AppSetting
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}