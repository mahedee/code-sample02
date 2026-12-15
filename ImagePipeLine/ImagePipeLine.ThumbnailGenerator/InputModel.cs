// Author: Mahedee Hasan
// Description: Input payload passed by Step Functions to the thumbnail generator Lambda.
namespace ImagePipeLine.ThumbnailGenerator;

public class InputModel
{
    public string BucketName { get; set; } = string.Empty;

    public string ObjectKey { get; set; } = string.Empty;

    public string ThumbnailBucketName { get; set; } = string.Empty;
}
