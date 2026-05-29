using Avalonia.Controls;
using LibrarySystem.ViewModels;

namespace LibrarySystem.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
