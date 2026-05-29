using System.Collections.Generic;

namespace Lab3AsyncFiles.Models;

public readonly record struct WorkResult(
    int ProcessedFiles,
    int TotalMatches,
    IReadOnlyList<SearchMatch> Matches,
    bool HasMoreMatches);
