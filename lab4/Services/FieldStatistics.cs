namespace LibrarySystem.Services;

public sealed record FieldStatistics(
    string FieldName,
    int PaperCount,
    int TotalCitations,
    double AverageCitations,
    int LatestPublicationYear);
