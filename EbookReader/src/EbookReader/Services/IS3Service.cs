// Author: Mahedee Hasan

namespace EbookReader.Services;

/// <summary>
/// Provides S3 streaming access to book PDF files without saving them to disk.
/// </summary>
public interface IS3Service
{
    /// <summary>
    /// Streams a PDF from S3 into a <see cref="System.IO.MemoryStream"/> without
    /// writing the file to the local disk (copyright protection).
    /// </summary>
    Task<System.IO.MemoryStream> GetBookStreamAsync(string bucketName, string s3Key,
        CancellationToken ct = default);
}
