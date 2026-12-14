// Author: Mahedee Hasan

namespace S3Manager.Models;

/// <summary>Represents an S3 object with its key and size.</summary>
public sealed record ObjectInfo(string Key, long SizeBytes)
{
    /// <summary>Human-readable size (KB or MB).</summary>
    public string SizeDisplay => SizeBytes < 1024 * 1024
        ? $"{SizeBytes / 1024.0:F1} KB"
        : $"{SizeBytes / (1024.0 * 1024):F2} MB";
}
