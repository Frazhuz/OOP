using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Reactive;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using Lab3AsyncFiles.Models;
using ReactiveUI;

namespace Lab3AsyncFiles.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private const int MaximumLogLength = 12000;

    private readonly FileWorkProcessor _processor = new();
    private readonly StringBuilder _logBuilder = new();
    private CancellationTokenSource? _cancellationTokenSource;
    private string _folder = GetDefaultOutputFolder();
    private string _searchText = "error";
    private decimal _fileCount = 100;
    private decimal _linesPerFile = 250;
    private decimal _wordsPerLine = 14;
    private string _log = string.Empty;
    private string _status = "Готово";
    private double _progressValue;
    private double _progressMaximum = 100;
    private bool _isWorking;
    private bool _isCancelRequested;

    public MainWindowViewModel()
    {
        var canStart = this.WhenAnyValue(static viewModel => viewModel.IsWorking, isWorking => !isWorking);

        StartCommand = ReactiveCommand.CreateFromTask(StartAsync, canStart);
        SearchCommand = ReactiveCommand.CreateFromTask(SearchAsync, canStart);
        CancelCommand = ReactiveCommand.Create(CancelOperation);
    }

    public ReactiveCommand<Unit, Unit> StartCommand { get; }

    public ReactiveCommand<Unit, Unit> SearchCommand { get; }

    public ReactiveCommand<Unit, Unit> CancelCommand { get; }

    public ObservableCollection<string> Matches { get; } = [];

    public string Folder
    {
        get => _folder;
        set => this.RaiseAndSetIfChanged(ref _folder, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => this.RaiseAndSetIfChanged(ref _searchText, value);
    }

    public decimal FileCount
    {
        get => _fileCount;
        set => this.RaiseAndSetIfChanged(ref _fileCount, value);
    }

    public decimal LinesPerFile
    {
        get => _linesPerFile;
        set => this.RaiseAndSetIfChanged(ref _linesPerFile, value);
    }

    public decimal WordsPerLine
    {
        get => _wordsPerLine;
        set => this.RaiseAndSetIfChanged(ref _wordsPerLine, value);
    }

    public string Log
    {
        get => _log;
        private set => this.RaiseAndSetIfChanged(ref _log, value);
    }

    public string Status
    {
        get => _status;
        private set => this.RaiseAndSetIfChanged(ref _status, value);
    }

    public double ProgressValue
    {
        get => _progressValue;
        private set => this.RaiseAndSetIfChanged(ref _progressValue, value);
    }

    public double ProgressMaximum
    {
        get => _progressMaximum;
        private set => this.RaiseAndSetIfChanged(ref _progressMaximum, value);
    }

    public bool IsWorking
    {
        get => _isWorking;
        private set
        {
            if (!this.RaiseAndSetIfChanged(ref _isWorking, value))
            {
                return;
            }

            this.RaisePropertyChanged(nameof(CanEdit));
            this.RaisePropertyChanged(nameof(CanCancel));
        }
    }

    public bool IsCancelRequested
    {
        get => _isCancelRequested;
        private set
        {
            if (!this.RaiseAndSetIfChanged(ref _isCancelRequested, value))
            {
                return;
            }

            this.RaisePropertyChanged(nameof(CanCancel));
        }
    }

    public bool CanEdit => !IsWorking;

    public bool CanCancel => IsWorking && !IsCancelRequested;

    public void CancelOperation()
    {
        if (!CanCancel)
        {
            return;
        }

        IsCancelRequested = true;
        _cancellationTokenSource?.Cancel();
        AppendLog("Запрошена отмена...");
        Status = "Отмена...";
    }

    private async Task StartAsync()
    {
        if (_cancellationTokenSource is not null)
        {
            return;
        }

        var parameters = ReadParameters();
        if (parameters is null)
        {
            return;
        }

        _cancellationTokenSource = new CancellationTokenSource();
        IsWorking = true;
        IsCancelRequested = false;
        ResetOutput();

        var token = _cancellationTokenSource.Token;
        var progress = new UiProgress(ApplyProgress);

        try
        {
            var result = await Task.Run(
                () => _processor.GenerateAndSearchAsync(parameters.Value, progress, token),
                token);

            ShowMatches(result);
            AppendLog($"Готово. Найдено вхождений: {result.TotalMatches}. Обработано файлов: {result.ProcessedFiles}.");
            Status = "Завершено";
        }
        catch (OperationCanceledException)
        {
            AppendLog("Операция отменена пользователем.");
            Status = "Отменено";
        }
        catch (Exception ex)
        {
            AppendLog($"Ошибка: {ex.Message}");
            Status = "Ошибка";
        }
        finally
        {
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = null;
            IsWorking = false;
            IsCancelRequested = false;
        }
    }

    private async Task SearchAsync()
    {
        if (_cancellationTokenSource is not null)
        {
            return;
        }

        var folder = Folder.Trim();
        var searchText = SearchText.Trim();

        if (string.IsNullOrWhiteSpace(folder))
        {
            AppendLog("Укажите папку с TXT-файлами для поиска.");
            return;
        }

        if (string.IsNullOrWhiteSpace(searchText))
        {
            AppendLog("Укажите слово для поиска.");
            return;
        }

        _cancellationTokenSource = new CancellationTokenSource();
        IsWorking = true;
        IsCancelRequested = false;
        ResetOutput();

        var token = _cancellationTokenSource.Token;
        var progress = new UiProgress(ApplyProgress);

        try
        {
            var result = await Task.Run(
                () => _processor.SearchExistingFilesAsync(folder, searchText, progress, token),
                token);

            ShowMatches(result);
            AppendLog($"Поиск завершен. Найдено вхождений: {result.TotalMatches}. Обработано файлов: {result.ProcessedFiles}.");
            Status = "Завершено";
        }
        catch (OperationCanceledException)
        {
            AppendLog("Операция отменена пользователем.");
            Status = "Отменено";
        }
        catch (Exception ex)
        {
            AppendLog($"Ошибка: {ex.Message}");
            Status = "Ошибка";
        }
        finally
        {
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = null;
            IsWorking = false;
            IsCancelRequested = false;
        }
    }

    private WorkParameters? ReadParameters()
    {
        var folder = Folder.Trim();
        var searchText = SearchText.Trim();

        if (string.IsNullOrWhiteSpace(folder))
        {
            AppendLog("Укажите папку для генерации файлов.");
            return null;
        }

        if (string.IsNullOrWhiteSpace(searchText))
        {
            AppendLog("Укажите слово для поиска.");
            return null;
        }

        return new WorkParameters(
            folder,
            searchText,
            DecimalToInt(FileCount, 100),
            DecimalToInt(LinesPerFile, 250),
            DecimalToInt(WordsPerLine, 14));
    }

    private void ApplyProgress(WorkUpdate update)
    {
        ProgressMaximum = update.TotalSteps;
        ProgressValue = update.CompletedSteps;
        Status = $"{update.CompletedSteps}/{update.TotalSteps}";
        AppendLog(update.Message);
    }

    private void ResetOutput()
    {
        _logBuilder.Clear();
        Log = string.Empty;
        Matches.Clear();
        ProgressValue = 0;
    }

    private void ShowMatches(WorkResult result)
    {
        Matches.Clear();

        foreach (var match in result.Matches)
        {
            Matches.Add($"{Path.GetFileName(match.FilePath)}:{match.LineNumber} ({match.Occurrences}) {match.LineText}");
        }

        if (result.HasMoreMatches)
        {
            Matches.Add("Показаны первые 1000 строк с совпадениями. Остальные учтены в общем количестве.");
        }

        if (Matches.Count == 0)
        {
            Matches.Add("Совпадений не найдено.");
        }
    }

    private void AppendLog(string message)
    {
        _logBuilder.Append('[')
            .Append(DateTime.Now.ToString("HH:mm:ss"))
            .Append("] ")
            .Append(message)
            .AppendLine();

        if (_logBuilder.Length > MaximumLogLength)
        {
            _logBuilder.Remove(0, _logBuilder.Length - MaximumLogLength);
        }

        Log = _logBuilder.ToString();
    }

    private static int DecimalToInt(decimal value, int fallback)
    {
        return Math.Max(1, Convert.ToInt32(value == 0 ? fallback : value));
    }

    private static string GetDefaultOutputFolder()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Lab3AsyncFiles.csproj")))
            {
                return Path.Combine(directory.FullName, "GeneratedFiles");
            }

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "GeneratedFiles");
    }

    private sealed class UiProgress : IProgress<WorkUpdate>
    {
        private readonly Action<WorkUpdate> _apply;
        private readonly object _syncRoot = new();
        private WorkUpdate _latestUpdate;
        private bool _hasUpdate;
        private bool _isScheduled;

        public UiProgress(Action<WorkUpdate> apply)
        {
            _apply = apply;
        }

        public void Report(WorkUpdate value)
        {
            lock (_syncRoot)
            {
                _latestUpdate = value;
                _hasUpdate = true;

                if (_isScheduled)
                {
                    return;
                }

                _isScheduled = true;
            }

            Dispatcher.UIThread.Post(ProcessLatest, DispatcherPriority.Background);
        }

        private void ProcessLatest()
        {
            WorkUpdate update;

            lock (_syncRoot)
            {
                if (!_hasUpdate)
                {
                    _isScheduled = false;
                    return;
                }

                update = _latestUpdate;
                _hasUpdate = false;
                _isScheduled = false;
            }

            _apply(update);
        }
    }
}
