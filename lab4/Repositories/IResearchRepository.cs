using LibrarySystem.Models;

namespace LibrarySystem.Repositories;

public interface IResearchRepository
{
    IReadOnlyList<ResearchPaper> GetResearchPapers();

    IReadOnlyList<Scientist> GetScientists();

    IReadOnlyList<Field> GetFields();

    Scientist AddScientist(string fullName, string organization);

    Field AddField(string name);

    ResearchPaper AddResearchPaper(
        string title,
        Scientist scientist,
        Field field,
        int publicationYear,
        int citationCount,
        string doi);

    void UpdateResearchPaper(
        ResearchPaper paper,
        string title,
        Scientist scientist,
        Field field,
        int publicationYear,
        int citationCount,
        string doi);

    void DeleteResearchPaper(ResearchPaper paper);
}
