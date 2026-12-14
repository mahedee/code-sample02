// Author: Mahedee Hasan

using EbookReader.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace EbookReader.Views;

public partial class BookshelfWindow : Window
{
    public BookshelfWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is BookshelfViewModel vm)
            vm.LoadBooksCommand.Execute(null);
    }

    private void BookItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is BookshelfViewModel vm && vm.SelectedBook is not null)
            vm.OpenBookCommand.Execute(vm.SelectedBook);
    }
}
