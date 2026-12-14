// Author: Mahedee Hasan

using EbookReader.ViewModels;
using System.ComponentModel;
using System.Windows;

namespace EbookReader.Views;

public partial class ReaderWindow : Window
{
    private bool _bookmarkSaved;

    public ReaderWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ReaderViewModel vm)
            vm.LoadDocumentCommand.Execute(null);
    }

    /// <summary>
    /// After the document finishes loading, navigate to the last bookmarked page.
    /// </summary>
    private void PdfViewer_DocumentLoaded(object sender, EventArgs e)
    {
        if (DataContext is ReaderViewModel vm && vm.InitialPage > 1)
        {
            pdfViewer.GotoPage(vm.InitialPage);
        }
    }

    /// <summary>
    /// Saves the current page to DynamoDB when the Bookmark button is clicked.
    /// </summary>
    private async void BookmarkButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ReaderViewModel vm)
        {
            _bookmarkSaved = true;
            await vm.SaveBookmarkAsync(pdfViewer.CurrentPage);
        }
    }

    /// <summary>
    /// Saves the current page when the window is closed (auto-save reading progress).
    /// </summary>
    private async void Window_Closing(object sender, CancelEventArgs e)
    {
        if (!_bookmarkSaved && DataContext is ReaderViewModel vm)
        {
            await vm.SaveBookmarkAsync(pdfViewer.CurrentPage);
        }
    }
}
