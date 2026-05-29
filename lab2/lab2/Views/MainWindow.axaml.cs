using Avalonia.Controls;
using Avalonia.Platform.Storage;
using lab2.ViewModels;
using System;
using System.Threading.Tasks;

namespace lab2.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);

            if (DataContext is MainWindowViewModel viewModel)
            {
                viewModel.PickImageFileAsync = PickImageFileAsync;
            }
        }

        private async Task<string?> PickImageFileAsync()
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Выберите изображение",
                AllowMultiple = false,
                FileTypeFilter =
                [
                    FilePickerFileTypes.ImageAll
                ]
            });

            return files.Count == 0 ? null : files[0].TryGetLocalPath();
        }
    }
}
