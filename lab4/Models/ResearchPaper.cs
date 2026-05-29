namespace LibrarySystem.Models;

public sealed class ResearchPaper
{
    public ResearchPaper(
        int id,
        string title,
        Scientist scientist,
        Field field,
        int publicationYear,
        int citationCount,
        string doi)
    {
        Id = id;
        Title = title;
        Scientist = scientist;
        Field = field;
        PublicationYear = publicationYear;
        CitationCount = citationCount;
        Doi = doi;
    }

    public int Id { get; }

    public string Title { get; private set; }

    public Scientist Scientist { get; private set; }

    public Field Field { get; private set; }

    public int PublicationYear { get; private set; }

    public int CitationCount { get; private set; }

    public string Doi { get; private set; }

    public void Update(
        string title,
        Scientist scientist,
        Field field,
        int publicationYear,
        int citationCount,
        string doi)
    {
        Title = title;
        Scientist = scientist;
        Field = field;
        PublicationYear = publicationYear;
        CitationCount = citationCount;
        Doi = doi;
    }

    public override string ToString()
    {
        return $"{Title} ({PublicationYear}) - {Scientist.FullName} - {Field.Name}, цитирований: {CitationCount}";
    }
}
