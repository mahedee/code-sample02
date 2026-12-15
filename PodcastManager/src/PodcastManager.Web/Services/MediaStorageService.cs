// Author: Mahedee Hasan
// Description: S3 media storage service used to upload and delete podcast episode media files.
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using PodcastManager.Web.Services;

namespace PodcastManager.Web.Services;

public sealed class MediaStorageService : IMediaStorageService
{
    private readonly string _bucketName;
    private readonly IAmazonS3 _s3Client;
    private readonly bool _useLocalFallback;

    public MediaStorageService(IConfiguration configuration)
    {
        _bucketName = configuration["AWS:S3Bucket"] ?? throw new InvalidOperationException("AWS:S3Bucket configuration value was not found.");
        _useLocalFallback = configuration.GetValue<bool>("AWS:UseLocalMediaFallback");

        var regionName = configuration["AWS:Region"] ?? "us-east-2";
        var regionEndpoint = RegionEndpoint.GetBySystemName(regionName);

        var accessKeyId = configuration["AWS:AccessKeyId"];
        var secretAccessKey = configuration["AWS:SecretAccessKey"];

        if (!string.IsNullOrWhiteSpace(accessKeyId) && !string.IsNullOrWhiteSpace(secretAccessKey))
        {
            var credentials = new BasicAWSCredentials(accessKeyId, secretAccessKey);
            _s3Client = new AmazonS3Client(credentials, regionEndpoint);
            return;
        }

        _s3Client = new AmazonS3Client(regionEndpoint);
    }

    public Task<string> UploadAudioAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
        => UploadAsync(content, fileName, "audio", cancellationToken);

    public Task<string> UploadVideoAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
        => UploadAsync(content, fileName, "video", cancellationToken);

    public Task DeleteAsync(string objectKey, CancellationToken cancellationToken = default)
        => _useLocalFallback
            ? Task.CompletedTask
            : _s3Client.DeleteObjectAsync(_bucketName, NormalizeObjectKey(objectKey), cancellationToken);

    private async Task<string> UploadAsync(Stream content, string fileName, string folder, CancellationToken cancellationToken)
    {
        if (_useLocalFallback)
        {
            return $"local://{folder}/{Path.GetFileName(fileName)}";
        }

        var sanitizedFileName = Path.GetFileName(fileName);
        var objectKey = $"{folder}/{Guid.NewGuid():N}-{sanitizedFileName}";

        var request = new PutObjectRequest
        {
            BucketName = _bucketName,
            Key = objectKey,
            InputStream = content,
            AutoCloseStream = false
        };

        await _s3Client.PutObjectAsync(request, cancellationToken);
        return $"s3://{_bucketName}/{objectKey}";
    }

    private static string NormalizeObjectKey(string objectKey)
    {
        if (objectKey.StartsWith("local://", StringComparison.OrdinalIgnoreCase))
        {
            return objectKey[8..].TrimStart('/');
        }

        if (objectKey.StartsWith("s3://", StringComparison.OrdinalIgnoreCase))
        {
            var withoutScheme = objectKey[5..];
            var firstSlashIndex = withoutScheme.IndexOf('/');
            return firstSlashIndex >= 0 ? withoutScheme[(firstSlashIndex + 1)..] : withoutScheme;
        }

        return objectKey.TrimStart('/');
    }
}