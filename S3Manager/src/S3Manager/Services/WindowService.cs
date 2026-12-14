// Author: Mahedee Hasan

namespace S3Manager.Services;

/// <summary>
/// WPF implementation of <see cref="IWindowService"/>.
/// Window factories are injected as delegates so this class stays free of
/// concrete View types and can be registered in the composition root (App.xaml.cs).
/// </summary>
public sealed class WindowService : IWindowService
{
    private readonly Action _showBucketLevelOperations;
    private readonly Action _showObjectLevelOperations;

    public WindowService(Action showBucketLevelOperations, Action showObjectLevelOperations)
    {
        ArgumentNullException.ThrowIfNull(showBucketLevelOperations);
        ArgumentNullException.ThrowIfNull(showObjectLevelOperations);
        _showBucketLevelOperations = showBucketLevelOperations;
        _showObjectLevelOperations = showObjectLevelOperations;
    }

    public void ShowBucketLevelOperations() => _showBucketLevelOperations();
    public void ShowObjectLevelOperations() => _showObjectLevelOperations();
}
