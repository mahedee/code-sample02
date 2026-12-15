// Author: Mahedee Hasan
// Description: Lambda function that detects image labels and stores metadata in DynamoDB.
using System.Globalization;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Rekognition;
using Amazon.Rekognition.Model;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace ImagePipeLine.LabelDetector;

public class Function
{
    private readonly IAmazonRekognition _rekognition;
    private readonly IAmazonDynamoDB _dynamoDb;

    public Function()
        : this(new AmazonRekognitionClient(), new AmazonDynamoDBClient())
    {
    }

    public Function(IAmazonRekognition rekognition, IAmazonDynamoDB dynamoDb)
    {
        _rekognition = rekognition;
        _dynamoDb = dynamoDb;
    }

    public async Task<object> FunctionHandler(InputModel input, ILambdaContext context)
    {
        var tableName = Environment.GetEnvironmentVariable("DDB_TABLE_NAME") ?? "Lab4ImageLabels";

        var detectRequest = new DetectLabelsRequest
        {
            Image = new Image
            {
                S3Object = new S3Object
                {
                    Bucket = input.BucketName,
                    Name = input.ObjectKey
                }
            },
            MaxLabels = 20,
            MinConfidence = input.ConfidenceThreshold
        };

        var detectResponse = await _rekognition.DetectLabelsAsync(detectRequest);
        var now = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
        var imageUrl = $"https://{input.BucketName}.s3.amazonaws.com/{Uri.EscapeDataString(input.ObjectKey)}";

        var savedCount = 0;

        foreach (var label in detectResponse.Labels.Where(l => l.Confidence.GetValueOrDefault() >= input.ConfidenceThreshold))
        {
            var confidence = label.Confidence.GetValueOrDefault();

            var putRequest = new PutItemRequest
            {
                TableName = tableName,
                Item = new Dictionary<string, AttributeValue>
                {
                    ["ImageKey"] = new AttributeValue { S = input.ObjectKey },
                    ["LabelName"] = new AttributeValue { S = label.Name },
                    ["Confidence"] = new AttributeValue { N = confidence.ToString("F2", CultureInfo.InvariantCulture) },
                    ["BucketName"] = new AttributeValue { S = input.BucketName },
                    ["ImageUrl"] = new AttributeValue { S = imageUrl },
                    ["DetectedAtUtc"] = new AttributeValue { S = now }
                }
            };

            await _dynamoDb.PutItemAsync(putRequest);
            savedCount++;
        }

        return new
        {
            input.BucketName,
            input.ObjectKey,
            input.ThumbnailBucketName,
            input.ConfidenceThreshold,
            SavedLabels = savedCount
        };
    }
}
