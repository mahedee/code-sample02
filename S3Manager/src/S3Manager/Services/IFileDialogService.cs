// Author: Mahedee Hasan

namespace S3Manager.Services;

/// <summary>Abstracts OS file dialogs so ViewModels stay testable.</summary>
public interface IFileDialogService
{
    /// <summary>Opens an Open File dialog and returns the selected path, or null if cancelled.</summary>
    string? BrowseForFile(string title = "Select file");

    /// <summary>Opens a Save File dialog seeded with <paramref name="suggestedFileName"/> and returns the chosen path, or null if cancelled.</summary>
    string? BrowseForSaveLocation(string suggestedFileName);
}
