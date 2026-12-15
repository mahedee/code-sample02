// Author: Mahedee Hasan
// Description: Input payload passed by Step Functions to the label detector Lambda.
namespace ImagePipeLine.LabelDetector;

public class InputModel
{
    public string BucketName { get; set; } = string.Empty;

    public string ObjectKey { get; set; } = string.Empty;

    public string ThumbnailBucketName { get; set; } = string.Empty;

    public float ConfidenceThreshold { get; set; } = 80.0f;
}
