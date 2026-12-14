// Author: Mahedee Hasan

using Amazon.S3;
using Amazon.S3.Model;
using System.IO;

namespace EbookReader.Services;

/// <summary>
/// AWS S3 implementation of <see cref="IS3Service"/>.
/// Streams book PDF content directly into memory — never writes to disk.
/// </summary>
public sealed class S3Service : IS3Service
{
    private readonly IAmazonS3 _s3Client;

    public S3Service(IAmazonS3 s3Client)
    {
        ArgumentNullException.ThrowIfNull(s3Client);
        _s3Client = s3Client;
    }

    public async Task<MemoryStream> GetBookStreamAsync(string bucketName, string s3Key,
        CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        ArgumentException.ThrowIfNullOrWhiteSpace(s3Key);

        var request = new GetObjectRequest
        {
            BucketName = bucketName,
            Key        = s3Key
        };

        using var response = await _s3Client.GetObjectAsync(request, ct).ConfigureAwait(false);

        var ms = new MemoryStream();
        await response.ResponseStream.CopyToAsync(ms, ct).ConfigureAwait(false);
        ms.Position = 0;
        return ms;
    }
}
