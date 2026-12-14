// Author: Mahedee Hasan

using Microsoft.Win32;

namespace S3Manager.Services;

/// <summary>WPF implementation of <see cref="IFileDialogService"/>.</summary>
public sealed class FileDialogService : IFileDialogService
{
    public string? BrowseForFile(string title = "Select file")
    {
        var dialog = new OpenFileDialog { Title = title };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    public string? BrowseForSaveLocation(string suggestedFileName)
    {
        var dialog = new SaveFileDialog
        {
            FileName = suggestedFileName,
            Title = "Save file as"
        };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
