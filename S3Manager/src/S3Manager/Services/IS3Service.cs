// Author: Mahedee Hasan

using S3Manager.Models;

namespace S3Manager.Services;

/// <summary>Provides Amazon S3 bucket and object operations.</summary>
public interface IS3Service
{
    // ── Bucket operations ────────────────────────────────────────────
    /// <summary>Lists all buckets in the AWS account.</summary>
    Task<IEnumerable<BucketInfo>> ListBucketsAsync(CancellationToken ct = default);

    /// <summary>Creates a new S3 bucket with the given name.</summary>
    Task CreateBucketAsync(string bucketName, CancellationToken ct = default);

    /// <summary>Deletes the specified S3 bucket.</summary>
    Task DeleteBucketAsync(string bucketName, CancellationToken ct = default);

    // ── Object operations ────────────────────────────────────────────
    /// <summary>Lists all objects in the specified bucket.</summary>
    Task<IEnumerable<ObjectInfo>> ListObjectsAsync(string bucketName, CancellationToken ct = default);

    /// <summary>Uploads a local file to the specified bucket.</summary>
    Task UploadObjectAsync(string bucketName, string localFilePath, CancellationToken ct = default);

    /// <summary>Downloads an object from the specified bucket to a local path.</summary>
    Task DownloadObjectAsync(string bucketName, string key, string localFilePath, CancellationToken ct = default);

    /// <summary>Deletes an object from the specified bucket.</summary>
    Task DeleteObjectAsync(string bucketName, string key, CancellationToken ct = default);
}
