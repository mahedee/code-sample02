// Author: Mahedee Hasan

namespace S3Manager.Services;

/// <summary>
/// Provides UI dialog interactions without coupling ViewModels to WPF.
/// </summary>
public interface IDialogService
{
    /// <summary>Shows an informational message to the user.</summary>
    void ShowInfo(string message, string title = "Information");

    /// <summary>Shows an error message to the user.</summary>
    void ShowError(string message, string title = "Error");

    /// <summary>Asks the user a yes/no question. Returns true if the user confirmed.</summary>
    bool Confirm(string message, string title = "Confirm");
}
