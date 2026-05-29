using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lab3AsyncFiles.Models;

public sealed class FileWorkProcessor
{
    private const int MaximumStoredMatches = 1000;

    private static readonly string[] Dictionary =
    [
        "async", "await", "token", "stream", "buffer", "file", "random", "search",
        "thread", "task", "data", "array", "progress", "cancel", "result", "text",
        "error"
    ];

    private readonly Random _random = new();

    public async Task<WorkResult> GenerateAndSearchAsync(
        WorkParameters parameters,
        IProgress<WorkUpdate> progress,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(parameters.Folder);

        var totalSteps = parameters.FileCount * 2;
        var completedSteps = 0;
        var totalMatches = 0;
        var foundMatches = new List<SearchMatch>();
        var hasMoreMatches = false;

        progress.Report(new WorkUpdate(0, totalSteps, $"Генерация {parameters.FileCount} файлов"));

        for (var index = 1; index <= parameters.FileCount; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var filePath = Path.Combine(parameters.Folder, $"file_{index:000}.txt");
            var content = CreateRandomText(parameters.LinesPerFile, parameters.WordsPerLine, cancellationToken);
            await File.WriteAllTextAsync(filePath, content, Encoding.UTF8, cancellationToken).ConfigureAwait(false);

            completedSteps++;
            progress.Report(new WorkUpdate(completedSteps, totalSteps, $"Создан файл {Path.GetFileName(filePath)}"));
        }

        progress.Report(new WorkUpdate(completedSteps, totalSteps, "Проверка созданных TXT-файлов"));

        for (var index = 1; index <= parameters.FileCount; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var filePath = Path.Combine(parameters.Folder, $"file_{index:000}.txt");
            var content = await File.ReadAllTextAsync(filePath, Encoding.UTF8, cancellationToken).ConfigureAwait(false);
            var matches = FindMatches(filePath, content, parameters.SearchText, cancellationToken);
            var fileMatches = matches.Sum(static match => match.Occurrences);
            totalMatches += fileMatches;
            AddStoredMatches(foundMatches, matches, ref hasMoreMatches);

            completedSteps++;
            progress.Report(new WorkUpdate(
                completedSteps,
                totalSteps,
                $"{Path.GetFileName(filePath)}: найдено {fileMatches}"));
        }

        return new WorkResult(parameters.FileCount, totalMatches, foundMatches, hasMoreMatches);
    }

    public async Task<WorkResult> SearchExistingFilesAsync(
        string folder,
        string searchText,
        IProgress<WorkUpdate> progress,
        CancellationToken cancellationToken)
    {
        if (!Directory.Exists(folder))
        {
            throw new DirectoryNotFoundException($"Папка не найдена: {folder}");
        }

        var completedSteps = 0;
        var totalMatches = 0;
        var foundMatches = new List<SearchMatch>();
        var hasMoreMatches = false;

        progress.Report(new WorkUpdate(0, 1, "Начата проверка TXT-файлов"));

        foreach (var filePath in Directory.EnumerateFiles(folder, "*.txt", SearchOption.AllDirectories))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var content = await File.ReadAllTextAsync(filePath, Encoding.UTF8, cancellationToken).ConfigureAwait(false);
            var matches = FindMatches(filePath, content, searchText, cancellationToken);
            var fileMatches = matches.Sum(static match => match.Occurrences);
            totalMatches += fileMatches;
            AddStoredMatches(foundMatches, matches, ref hasMoreMatches);

            completedSteps++;
            progress.Report(new WorkUpdate(
                completedSteps,
                completedSteps + 1,
                $"{Path.GetFileName(filePath)}: найдено {fileMatches}"));
        }

        if (completedSteps == 0)
        {
            progress.Report(new WorkUpdate(0, 1, "В выбранной папке нет TXT-файлов для проверки."));
        }

        return new WorkResult(completedSteps, totalMatches, foundMatches, hasMoreMatches);
    }

    private string CreateRandomText(int linesPerFile, int wordsPerLine, CancellationToken cancellationToken)
    {
        var builder = new StringBuilder(linesPerFile * wordsPerLine * 8);

        for (var line = 0; line < linesPerFile; line++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            for (var word = 0; word < wordsPerLine; word++)
            {
                if (word > 0)
                {
                    builder.Append(' ');
                }

                builder.Append(Dictionary[_random.Next(Dictionary.Length)]);
            }

            builder.AppendLine();
        }

        return builder.ToString();
    }

    private static void AddStoredMatches(
        List<SearchMatch> storedMatches,
        IReadOnlyList<SearchMatch> newMatches,
        ref bool hasMoreMatches)
    {
        if (newMatches.Count == 0)
        {
            return;
        }

        var available = MaximumStoredMatches - storedMatches.Count;
        if (available <= 0)
        {
            hasMoreMatches = true;
            return;
        }

        storedMatches.AddRange(newMatches.Take(available));
        hasMoreMatches = hasMoreMatches || newMatches.Count > available;
    }

    private static IReadOnlyList<SearchMatch> FindMatches(
        string filePath,
        string content,
        string searchText,
        CancellationToken cancellationToken)
    {
        var matches = new List<SearchMatch>();
        using var reader = new StringReader(content);

        var lineNumber = 0;
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            cancellationToken.ThrowIfCancellationRequested();

            lineNumber++;
            var count = CountOccurrences(line, searchText);
            if (count > 0)
            {
                matches.Add(new SearchMatch(filePath, lineNumber, count, line.Trim()));
            }
        }

        return matches;
    }

    private static int CountOccurrences(string content, string searchText)
    {
        var count = 0;
        var startIndex = 0;

        while (true)
        {
            var index = content.IndexOf(searchText, startIndex, StringComparison.OrdinalIgnoreCase);
            if (index < 0)
            {
                return count;
            }

            count++;
            startIndex = index + searchText.Length;
        }
    }
}
