using Avalonia.Media.Imaging;
using Avalonia.Threading;
using lab2.Models;
using ReactiveUI;
using SkiaSharp;
using System;
using System.Diagnostics;
using System.IO;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;

namespace lab2.ViewModels;

public class MainWindowViewModel : ReactiveObject
{
    private readonly ImageProcessor _processor = new();
    private Bitmap? _displayImage;
    private SKBitmap? _sourceImage;
    private string _executionTime = "Загрузите изображение и запустите обработку.";
    private string _selectedFileName = "Файл не выбран";
    private bool _isProcessing;

    public Bitmap? DisplayImage
    {
        get => _displayImage;
        private set => this.RaiseAndSetIfChanged(ref _displayImage, value);
    }

    public string ExecutionTime
    {
        get => _executionTime;
        private set => this.RaiseAndSetIfChanged(ref _executionTime, value);
    }

    public string SelectedFileName
    {
        get => _selectedFileName;
        private set => this.RaiseAndSetIfChanged(ref _selectedFileName, value);
    }

    public bool IsProcessing
    {
        get => _isProcessing;
        private set => this.RaiseAndSetIfChanged(ref _isProcessing, value);
    }

    public SKBitmap? SourceImage
    {
        get => _sourceImage;
        private set => this.RaiseAndSetIfChanged(ref _sourceImage, value);
    }

    public Func<Task<string?>>? PickImageFileAsync { get; set; }

    public ReactiveCommand<Unit, Unit> LoadImageCommand { get; }
    public ReactiveCommand<Unit, Unit> ApplyFilterCommand { get; }

    public MainWindowViewModel()
    {
        var canRun = this.WhenAnyValue(x => x.IsProcessing, isProcessing => !isProcessing);
        var canApply = this.WhenAnyValue(
            x => x.SourceImage,
            x => x.IsProcessing,
            (sourceImage, isProcessing) => sourceImage != null && !isProcessing);

        LoadImageCommand = ReactiveCommand.CreateFromTask(LoadImageAsync, canRun);
        ApplyFilterCommand = ReactiveCommand.CreateFromTask(ApplySepiaAsync, canApply);
    }

    private static async Task RunOnUiThreadAsync(Action action)
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            action();
            return;
        }

        await Dispatcher.UIThread.InvokeAsync(action);
    }

    private async Task LoadImageAsync()
    {
        if (PickImageFileAsync == null)
        {
            await RunOnUiThreadAsync(() => ExecutionTime = "Диалог выбора файла недоступен.");
            return;
        }

        string? path = Dispatcher.UIThread.CheckAccess()
            ? await PickImageFileAsync()
            : await Dispatcher.UIThread.InvokeAsync(async () => await PickImageFileAsync());

        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        await RunOnUiThreadAsync(() =>
        {
            IsProcessing = true;
            ExecutionTime = "Загрузка изображения...";
        });

        try
        {
            var loaded = await Task.Run(() => LoadImage(path));

            await RunOnUiThreadAsync(() =>
            {
                ReplaceSourceImage(loaded);
                ReplaceDisplayImage(ConvertSkBitmapToAvaloniaBitmap(loaded));
                SelectedFileName = Path.GetFileName(path);
                ExecutionTime = "Изображение загружено. Нажмите \"Применить сепию\".";
            });
        }
        catch (Exception ex)
        {
            await RunOnUiThreadAsync(() =>
            {
                ExecutionTime = $"Не удалось загрузить изображение: {ex.Message}";
            });
        }
        finally
        {
            await RunOnUiThreadAsync(() => IsProcessing = false);
        }
    }

    private async Task ApplySepiaAsync()
    {
        var sourceImage = _sourceImage;
        if (sourceImage == null)
        {
            return;
        }

        await RunOnUiThreadAsync(() =>
        {
            IsProcessing = true;
            ExecutionTime = "Обработка изображения...";
        });

        try
        {
            var result = await Task.Run(() => ProcessImage(sourceImage));

            await RunOnUiThreadAsync(() =>
            {
                using var displayImage = result.Image;
                ReplaceDisplayImage(ConvertSkBitmapToAvaloniaBitmap(displayImage));
                ExecutionTime = FormatComparison(result.SingleThreadMilliseconds, result.ParallelMilliseconds);
            });
        }
        catch (Exception ex)
        {
            await RunOnUiThreadAsync(() =>
            {
                ExecutionTime = $"Ошибка обработки: {ex.Message}";
            });
        }
        finally
        {
            await RunOnUiThreadAsync(() => IsProcessing = false);
        }
    }

    private SKBitmap LoadImage(string path)
    {
        using var decoded = SKBitmap.Decode(path)
            ?? throw new InvalidOperationException("формат файла не распознан");

        using var normalized = decoded.Copy(SKColorType.Bgra8888)
            ?? throw new InvalidOperationException("не удалось привести изображение к BGRA8888");

        return normalized.Copy();
    }

    private ProcessingResult ProcessImage(SKBitmap sourceImage)
    {
        using var singleThreadImage = sourceImage.Copy();
        using var parallelImage = sourceImage.Copy();

        long singleThreadTime = Measure(() => _processor.ApplySepia(singleThreadImage, useParallel: false));
        long parallelTime = Measure(() => _processor.ApplySepia(parallelImage, useParallel: true));
        SKBitmap displayImage = parallelImage.Copy();

        return new ProcessingResult(displayImage, singleThreadTime, parallelTime);
    }

    private static long Measure(Action action)
    {
        var stopwatch = Stopwatch.StartNew();
        action();
        stopwatch.Stop();
        return stopwatch.ElapsedMilliseconds;
    }

    private static string FormatComparison(long singleThreadMilliseconds, long parallelMilliseconds)
    {
        if (parallelMilliseconds == 0)
        {
            return $"Однопоточно: {singleThreadMilliseconds} мс | Parallel: {parallelMilliseconds} мс";
        }

        double speedup = (double)singleThreadMilliseconds / parallelMilliseconds;
        return $"Однопоточно: {singleThreadMilliseconds} мс | Parallel: {parallelMilliseconds} мс | Ускорение: {speedup:0.00}x";
    }

    private void ReplaceSourceImage(SKBitmap image)
    {
        var oldImage = SourceImage;
        SourceImage = image;
        oldImage?.Dispose();
    }

    private void ReplaceDisplayImage(Bitmap image)
    {
        var oldImage = _displayImage;
        DisplayImage = image;
        oldImage?.Dispose();
    }

    private static Bitmap ConvertSkBitmapToAvaloniaBitmap(SKBitmap skiaBmp)
    {
        using var image = SKImage.FromBitmap(skiaBmp);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = new MemoryStream();
        data.SaveTo(stream);
        stream.Seek(0, SeekOrigin.Begin);
        return new Bitmap(stream);
    }

    private sealed record ProcessingResult(SKBitmap Image, long SingleThreadMilliseconds, long ParallelMilliseconds);
}
