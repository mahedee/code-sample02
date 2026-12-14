// Author: Mahedee Hasan

namespace EbookReader.Services;

/// <summary>
/// Provides UI dialog interactions without coupling ViewModels to WPF.
/// </summary>
public interface IDialogService
{
    void ShowInfo(string message, string title = "Information");
    void ShowError(string message, string title = "Error");
    bool Confirm(string message, string title = "Confirm");
}
