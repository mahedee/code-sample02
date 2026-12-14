// Author: Mahedee Hasan

using System.Windows;

namespace EbookReader.Services;

/// <summary>
/// WPF implementation of <see cref="IDialogService"/> using MessageBox.
/// </summary>
public sealed class DialogService : IDialogService
{
    public void ShowInfo(string message, string title = "Information")
        => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

    public void ShowError(string message, string title = "Error")
        => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);

    public bool Confirm(string message, string title = "Confirm")
        => MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question)
           == MessageBoxResult.Yes;
}
