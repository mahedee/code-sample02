// Author: Mahedee Hasan

namespace S3Manager.Models;

/// <summary>Represents an Amazon S3 bucket with its name and creation date.</summary>
public sealed record BucketInfo(string Name, DateTime CreationDate);
