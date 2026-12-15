// Author: Mahedee Hasan
// Description: Lambda function that generates and uploads image thumbnails to S3.
using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.S3.Model;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace ImagePipeLine.ThumbnailGenerator;

public class Function
{
    private readonly IAmazonS3 _s3;

    public Function()
        : this(new AmazonS3Client())
    {
    }

    public Function(IAmazonS3 s3)
    {
        _s3 = s3;
    }

    public async Task<object> FunctionHandler(InputModel input, ILambdaContext context)
    {
        var getResponse = await _s3.GetObjectAsync(input.BucketName, input.ObjectKey);
        await using var sourceStream = getResponse.ResponseStream;

        using var image = await Image.LoadAsync(sourceStream);
        image.Mutate(x => x.Resize(new ResizeOptions
        {
            Mode = ResizeMode.Max,
            Size = new Size(200, 200)
        }));

        await using var outputStream = new MemoryStream();
        await image.SaveAsJpegAsync(outputStream);
        outputStream.Position = 0;

        var fileName = Path.GetFileNameWithoutExtension(input.ObjectKey);
        var thumbKey = $"thumb/{fileName}_thumb.jpg";

        var putRequest = new PutObjectRequest
        {
            BucketName = input.ThumbnailBucketName,
            Key = thumbKey,
            InputStream = outputStream,
            ContentType = "image/jpeg"
        };

        await _s3.PutObjectAsync(putRequest);

        return new
        {
            SourceBucket = input.BucketName,
            SourceKey = input.ObjectKey,
            ThumbnailBucket = input.ThumbnailBucketName,
            ThumbnailKey = thumbKey
        };
    }
}
