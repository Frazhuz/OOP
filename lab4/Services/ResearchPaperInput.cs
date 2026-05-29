using LibrarySystem.Models;

namespace LibrarySystem.Services;

public sealed record ResearchPaperInput(
    string Title,
    Scientist? Scientist,
    Field? Field,
    string PublicationYear,
    string CitationCount,
    string Doi);
