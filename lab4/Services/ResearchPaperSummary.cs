namespace LibrarySystem.Services;

public sealed record ResearchPaperSummary(
    string Title,
    string ScientistName,
    string FieldName,
    int PublicationYear,
    int CitationCount);
