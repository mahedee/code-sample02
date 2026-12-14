// Author: Mahedee Hasan

namespace S3Manager.Services;

/// <summary>Abstracts window navigation to keep ViewModels free of WPF types.</summary>
public interface IWindowService
{
    /// <summary>Opens the Bucket Level Operations window.</summary>
    void ShowBucketLevelOperations();

    /// <summary>Opens the Object Level Operations window.</summary>
    void ShowObjectLevelOperations();
}
