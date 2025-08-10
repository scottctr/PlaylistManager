using System;
using System.Collections.Generic;

namespace App.Core
{
    public interface ILibraryScanner
    {
        void ScanRoots(IEnumerable<string> roots);
        void UpsertLibraryFile(LibraryFile file);
        void ComputeHash(long libraryFileId);
    }

    public interface IPlaylistService
    {
        long Create(string name);
        void Append(long playlistId, IEnumerable<long> fileIds);
        Playlist Get(long playlistId);
        void SetOrder(long playlistId, IEnumerable<long> itemIdsInOrder);
        void WriteM3u8(long playlistId, string baseRoot);
    }

    public interface ITagService
    {
        TagVersion ReadTags(string fullPath);
        void WriteTags(string fullPath, TagVersion tagDto, byte[]? artBytes = null, int? targetSizePx = null);
        void UpsertDb(long libraryFileId, TagVersion tagDto, int? artSizePx, DateTime nowUtc);
        void SnapshotVersion(long libraryFileId, string source, TagVersion tagDto);
    }

    public interface IImageService
    {
        byte[] ResizeToMaxSquare(byte[] bytes, int maxPx);
        (bool exists, int? sizePx) ProbeEmbeddedArt(string fullPath);
    }
}