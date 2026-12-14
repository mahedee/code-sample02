// Author: Mahedee Hasan

using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using EbookReader.Models;
using System.Globalization;

namespace EbookReader.Services;

/// <summary>
/// AWS DynamoDB implementation of <see cref="IDynamoDbService"/>.
///
/// Table schema (table name from AwsSettings.DynamoDBTableName):
///   PK  Username  (String)
///   SK  BookId    (String)
///
/// User record:  BookId = "USER", Password = (String)
/// Book records: BookId = "book-xxx", Title, Author, S3Key, BucketName,
///               BookmarkPage (Number), BookmarkTime (ISO-8601 String)
///
/// GSI: Username-BookmarkTime-index (PK=Username, SK=BookmarkTime)
///      Created in the AWS Console to enable sorted queries.
/// </summary>
public sealed class DynamoDbService : IDynamoDbService
{
    private const string UserRecordKey = "USER";

    private readonly IAmazonDynamoDB _client;
    private readonly string _tableName;

    public DynamoDbService(IAmazonDynamoDB client, AwsSettings settings)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(settings);
        _client    = client;
        _tableName = settings.DynamoDBTableName;
    }

    // ── Login ────────────────────────────────────────────────────────

    public async Task<bool> ValidateLoginAsync(string username, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var request = new GetItemRequest
        {
            TableName = _tableName,
            Key = new Dictionary<string, AttributeValue>
            {
                ["Username"] = new() { S = username },
                ["BookId"]   = new() { S = UserRecordKey }
            }
        };

        var response = await _client.GetItemAsync(request).ConfigureAwait(false);

        if (!response.IsItemSet)
            return false;

        var storedPassword = response.Item.TryGetValue("Password", out var pw) ? pw.S : null;
        return string.Equals(storedPassword, password, StringComparison.Ordinal);
    }

    // ── Bookshelf ────────────────────────────────────────────────────

    public async Task<List<BookItem>> GetBookshelfAsync(string username)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);

        var request = new QueryRequest
        {
            TableName                 = _tableName,
            KeyConditionExpression    = "Username = :username",
            ExpressionAttributeValues = new Dictionary<string, AttributeValue>
            {
                [":username"] = new() { S = username }
            }
        };

        var allItems = new List<Dictionary<string, AttributeValue>>();
        QueryResponse response;
        do
        {
            response = await _client.QueryAsync(request).ConfigureAwait(false);
            allItems.AddRange(response.Items);
            request.ExclusiveStartKey = response.LastEvaluatedKey;
        }
        while (response.LastEvaluatedKey.Count > 0);

        // BookId is the sort key, so a FilterExpression cannot reference it; skip the user record here instead.
        return allItems
            .Where(item => item["BookId"].S != UserRecordKey)
            .Select(MapToBookItem)
            .OrderByDescending(b => b.BookmarkTime)   // ISO-8601 sorts lexicographically
            .ToList();
    }

    // ── Bookmark update ──────────────────────────────────────────────

    public async Task UpdateBookmarkAsync(string username, string bookId, int page)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(bookId);

        var request = new UpdateItemRequest
        {
            TableName = _tableName,
            Key = new Dictionary<string, AttributeValue>
            {
                ["Username"] = new() { S = username },
                ["BookId"]   = new() { S = bookId }
            },
            UpdateExpression          = "SET BookmarkPage = :page, BookmarkTime = :time",
            ExpressionAttributeValues = new Dictionary<string, AttributeValue>
            {
                [":page"] = new() { N = page.ToString(CultureInfo.InvariantCulture) },
                [":time"] = new() { S = DateTime.UtcNow.ToString("o") }
            }
        };

        await _client.UpdateItemAsync(request).ConfigureAwait(false);
    }

    // ── Mapping ──────────────────────────────────────────────────────

    private static BookItem MapToBookItem(Dictionary<string, AttributeValue> item)
    {
        static string Str(Dictionary<string, AttributeValue> d, string key)
            => d.TryGetValue(key, out var v) ? v.S ?? string.Empty : string.Empty;

        static int Num(Dictionary<string, AttributeValue> d, string key)
            => d.TryGetValue(key, out var v) && int.TryParse(v.N, out var n) ? n : 1;

        return new BookItem(
            BookId       : Str(item, "BookId"),
            Title        : Str(item, "Title"),
            Author       : Str(item, "Author"),
            S3Key        : Str(item, "S3Key"),
            BucketName   : Str(item, "BucketName"),
            BookmarkPage : Num(item, "BookmarkPage"),
            BookmarkTime : Str(item, "BookmarkTime")
        );
    }
}
