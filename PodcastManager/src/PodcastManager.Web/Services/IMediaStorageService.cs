// Author: Mahedee Hasan
// Description: Defines media upload and retrieval operations for S3 storage.

namespace PodcastManager.Web.Services;

public interface IMediaStorageService
{
    Task<string> UploadAudioAsync(Stream content, string fileName, CancellationToken cancellationToken = default);

    Task<string> UploadVideoAsync(Stream content, string fileName, CancellationToken cancellationToken = default);

    Task DeleteAsync(string objectKey, CancellationToken cancellationToken = default);
}