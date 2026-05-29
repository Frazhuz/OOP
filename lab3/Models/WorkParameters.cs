namespace Lab3AsyncFiles.Models;

public readonly record struct WorkParameters(
    string Folder,
    string SearchText,
    int FileCount,
    int LinesPerFile,
    int WordsPerLine);
