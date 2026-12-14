// Author: Mahedee Hasan

using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using S3Manager.Models;
using System.IO;
using LabBucketInfo = S3Manager.Models.BucketInfo;

namespace S3Manager.Services;

/// <summary>Amazon S3 implementation of <see cref="IS3Service"/>.</summary>
public sealed class S3Service : IS3Service
{
    private readonly IAmazonS3 _s3Client;

    public S3Service(IAmazonS3 s3Client)
    {
        ArgumentNullException.ThrowIfNull(s3Client);
        _s3Client = s3Client;
    }

    // ── Bucket operations ───────────────────────────────────────────

    public async Task<IEnumerable<LabBucketInfo>> ListBucketsAsync(CancellationToken ct = default)
    {
        var response = await _s3Client.ListBucketsAsync(ct).ConfigureAwait(false);
        return response.Buckets
            .OrderBy(b => b.BucketName)
            .Select(b => new LabBucketInfo(b.BucketName, b.CreationDate));
    }

    public async Task CreateBucketAsync(string bucketName, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        var request = new PutBucketRequest { BucketName = bucketName, UseClientRegion = true };
        var region = _s3Client.Config?.RegionEndpoint?.SystemName;
        if (!string.IsNullOrEmpty(region))
        {
            request.BucketRegion = S3Region.FindValue(region);
        }
        await _s3Client.PutBucketAsync(request, ct).ConfigureAwait(false);
    }

    public async Task DeleteBucketAsync(string bucketName, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        await _s3Client.DeleteBucketAsync(bucketName, ct).ConfigureAwait(false);
    }

    // ── Object operations ───────────────────────────────────────────

    public async Task<IEnumerable<ObjectInfo>> ListObjectsAsync(string bucketName, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        var request  = new ListObjectsV2Request { BucketName = bucketName };
        var objects  = new List<ObjectInfo>();
        ListObjectsV2Response response;
        do
        {
            response = await _s3Client.ListObjectsV2Async(request, ct).ConfigureAwait(false);
            objects.AddRange(response.S3Objects.Select(o => new ObjectInfo(o.Key, o.Size)));
            request.ContinuationToken = response.NextContinuationToken;
        }
        while (response.IsTruncated);

        return objects.OrderBy(o => o.Key);
    }

    public async Task UploadObjectAsync(string bucketName, string localFilePath, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        ArgumentException.ThrowIfNullOrWhiteSpace(localFilePath);
        using var utility = new TransferUtility(_s3Client);
        await utility.UploadAsync(localFilePath, bucketName, Path.GetFileName(localFilePath), ct)
                     .ConfigureAwait(false);
    }

    public async Task DownloadObjectAsync(string bucketName, string key, string localFilePath, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(localFilePath);
        var request = new GetObjectRequest { BucketName = bucketName, Key = key };
        using var response = await _s3Client.GetObjectAsync(request, ct).ConfigureAwait(false);
        await response.WriteResponseStreamToFileAsync(localFilePath, append: false, ct)
                      .ConfigureAwait(false);
    }

    public async Task DeleteObjectAsync(string bucketName, string key, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        await _s3Client.DeleteObjectAsync(bucketName, key, ct).ConfigureAwait(false);
    }
}
