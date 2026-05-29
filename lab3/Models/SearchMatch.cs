namespace Lab3AsyncFiles.Models;

public readonly record struct SearchMatch(
    string FilePath,
    int LineNumber,
    int Occurrences,
    string LineText);
