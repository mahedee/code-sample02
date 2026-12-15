// Author: Mahedee Hasan
// Description: DynamoDB repository for reading and writing episode comments.
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using PodcastManager.Web.Models;

namespace PodcastManager.Web.Data;

public sealed class CommentRepository
{
    private readonly IAmazonDynamoDB _dynamoDbClient;
    private readonly string _tableName;

    public CommentRepository(IConfiguration configuration)
    {
        _tableName = configuration["AWS:DynamoCommentsTable"] ?? throw new InvalidOperationException("AWS:DynamoCommentsTable configuration value was not found.");

        var regionName = configuration["AWS:Region"] ?? "us-east-2";
        var regionEndpoint = Amazon.RegionEndpoint.GetBySystemName(regionName);

        var accessKeyId = configuration["AWS:AccessKeyId"];
        var secretAccessKey = configuration["AWS:SecretAccessKey"];

        if (!string.IsNullOrWhiteSpace(accessKeyId) && !string.IsNullOrWhiteSpace(secretAccessKey))
        {
            var sessionToken = configuration["AWS:SessionToken"];
            AWSCredentials credentials = string.IsNullOrWhiteSpace(sessionToken)
                ? new BasicAWSCredentials(accessKeyId, secretAccessKey)
                : new SessionAWSCredentials(accessKeyId, secretAccessKey, sessionToken);

            _dynamoDbClient = new AmazonDynamoDBClient(credentials, regionEndpoint);
            return;
        }

        _dynamoDbClient = new AmazonDynamoDBClient(regionEndpoint);
    }

    public async Task<IReadOnlyList<CommentItem>> GetByEpisodeIdAsync(string episodeId, CancellationToken cancellationToken = default)
    {
        var response = await _dynamoDbClient.QueryAsync(new QueryRequest
        {
            TableName = _tableName,
            KeyConditionExpression = "EpisodeID = :episodeId",
            ExpressionAttributeValues = new Dictionary<string, AttributeValue>
            {
                [":episodeId"] = new AttributeValue { S = episodeId }
            }
        }, cancellationToken);

        return response.Items
            .Select(MapFromItem)
            .OrderByDescending(comment => comment.Timestamp)
            .ToList();
    }

    public async Task<CommentItem> SaveAsync(CommentItem comment, CancellationToken cancellationToken = default)
    {
        var item = new Dictionary<string, AttributeValue>
        {
            [nameof(CommentItem.EpisodeID)] = new AttributeValue { S = comment.EpisodeID },
            [nameof(CommentItem.CommentID)] = new AttributeValue { S = comment.CommentID },
            [nameof(CommentItem.PodcastID)] = new AttributeValue { S = comment.PodcastID },
            [nameof(CommentItem.UserID)] = new AttributeValue { S = comment.UserID },
            [nameof(CommentItem.UserDisplayName)] = new AttributeValue { S = comment.UserDisplayName },
            [nameof(CommentItem.Text)] = new AttributeValue { S = comment.Text },
            [nameof(CommentItem.Timestamp)] = new AttributeValue { S = comment.Timestamp.ToString("o") }
        };

        await _dynamoDbClient.PutItemAsync(new PutItemRequest
        {
            TableName = _tableName,
            Item = item
        }, cancellationToken);
        return comment;
    }

    public async Task<IReadOnlyList<CommentItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var comments = new List<CommentItem>();
        Dictionary<string, AttributeValue>? lastEvaluatedKey = null;

        do
        {
            var response = await _dynamoDbClient.ScanAsync(new ScanRequest
            {
                TableName = _tableName,
                ExclusiveStartKey = lastEvaluatedKey,
                ProjectionExpression = "EpisodeID, CommentID, PodcastID, UserID, UserDisplayName, #Text, #Timestamp",
                ExpressionAttributeNames = new Dictionary<string, string>
                {
                    ["#Text"] = "Text",
                    ["#Timestamp"] = "Timestamp"
                }
            }, cancellationToken);

            comments.AddRange(response.Items.Select(MapFromItem));
            lastEvaluatedKey = response.LastEvaluatedKey;
        }
        while (lastEvaluatedKey is not null && lastEvaluatedKey.Count > 0);

        return comments;
    }

    private static CommentItem MapFromItem(Dictionary<string, AttributeValue> item)
        => new()
        {
            EpisodeID = item.TryGetValue(nameof(CommentItem.EpisodeID), out var episodeId) ? episodeId.S ?? string.Empty : string.Empty,
            PodcastID = item.TryGetValue(nameof(CommentItem.PodcastID), out var podcastId) ? podcastId.S ?? string.Empty : string.Empty,
            CommentID = item.TryGetValue(nameof(CommentItem.CommentID), out var commentId) ? commentId.S ?? string.Empty : string.Empty,
            UserID = item.TryGetValue(nameof(CommentItem.UserID), out var userId) ? userId.S ?? string.Empty : string.Empty,
            UserDisplayName = item.TryGetValue(nameof(CommentItem.UserDisplayName), out var userDisplayName) ? userDisplayName.S ?? string.Empty : string.Empty,
            Text = item.TryGetValue(nameof(CommentItem.Text), out var text) ? text.S ?? string.Empty : string.Empty,
            Timestamp = item.TryGetValue(nameof(CommentItem.Timestamp), out var timestamp) && DateTime.TryParse(timestamp.S, out var parsedTimestamp)
                ? parsedTimestamp
                : DateTime.UtcNow
        };
}