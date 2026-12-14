// Author: Mahedee Hasan

namespace EbookReader.Models;

/// <summary>
/// Strongly-typed binding for the "AWS" section in appsettings.json.
/// </summary>
public sealed class AwsSettings
{
    public const string SectionName = "AWS";

    /// <summary>AWS region, e.g. "us-east-2".</summary>
    public string Region { get; init; } = string.Empty;

    /// <summary>IAM access key ID.</summary>
    public string AccessKey { get; init; } = string.Empty;

    /// <summary>IAM secret access key.</summary>
    public string SecretKey { get; init; } = string.Empty;

    /// <summary>DynamoDB table name for the Bookshelf.</summary>
    public string DynamoDBTableName { get; init; } = string.Empty;
}
