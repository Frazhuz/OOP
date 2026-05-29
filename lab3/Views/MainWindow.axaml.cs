using Avalonia.ReactiveUI;
using Lab3AsyncFiles.ViewModels;

namespace Lab3AsyncFiles.Views;

public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
