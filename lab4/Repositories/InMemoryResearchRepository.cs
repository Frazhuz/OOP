using LibrarySystem.Models;

namespace LibrarySystem.Repositories;

public sealed class InMemoryResearchRepository : IResearchRepository
{
    private readonly List<Scientist> _scientists;
    private readonly List<Field> _fields;
    private readonly List<ResearchPaper> _papers;
    private int _nextScientistId;
    private int _nextFieldId;
    private int _nextPaperId;

    public InMemoryResearchRepository()
    {
        _scientists =
        [
            new Scientist(1, "Ада Лавлейс", "Лондонский университет"),
            new Scientist(2, "Алан Тьюринг", "Кембриджский университет"),
            new Scientist(3, "Мария Кюри", "Сорбонна"),
            new Scientist(4, "Дмитрий Менделеев", "Санкт-Петербургский университет")
        ];

        _fields =
        [
            new Field(1, "Информатика"),
            new Field(2, "Математика"),
            new Field(3, "Физика"),
            new Field(4, "Химия")
        ];

        _papers =
        [
            new ResearchPaper(1, "Аналитическая машина и вычислительные методы", _scientists[0], _fields[0], 2020, 128, "10.1000/ada.2020.001"),
            new ResearchPaper(2, "Вычислимость и формальные алгоритмы", _scientists[1], _fields[1], 2019, 245, "10.1000/turing.2019.014"),
            new ResearchPaper(3, "Радиоактивность и свойства радия", _scientists[2], _fields[2], 2021, 312, "10.1000/curie.2021.077"),
            new ResearchPaper(4, "Периодическая классификация элементов", _scientists[3], _fields[3], 2018, 198, "10.1000/mendeleev.2018.003")
        ];

        _nextPaperId = _papers.Max(paper => paper.Id) + 1;
        _nextScientistId = _scientists.Max(scientist => scientist.Id) + 1;
        _nextFieldId = _fields.Max(field => field.Id) + 1;
    }

    public IReadOnlyList<ResearchPaper> GetResearchPapers() => _papers;

    public IReadOnlyList<Scientist> GetScientists() => _scientists;

    public IReadOnlyList<Field> GetFields() => _fields;

    public Scientist AddScientist(string fullName, string organization)
    {
        var scientist = new Scientist(_nextScientistId++, fullName, organization);
        _scientists.Add(scientist);
        return scientist;
    }

    public Field AddField(string name)
    {
        var field = new Field(_nextFieldId++, name);
        _fields.Add(field);
        return field;
    }

    public ResearchPaper AddResearchPaper(
        string title,
        Scientist scientist,
        Field field,
        int publicationYear,
        int citationCount,
        string doi)
    {
        var paper = new ResearchPaper(_nextPaperId++, title, scientist, field, publicationYear, citationCount, doi);
        _papers.Add(paper);
        return paper;
    }

    public void UpdateResearchPaper(
        ResearchPaper paper,
        string title,
        Scientist scientist,
        Field field,
        int publicationYear,
        int citationCount,
        string doi)
    {
        paper.Update(title, scientist, field, publicationYear, citationCount, doi);
    }

    public void DeleteResearchPaper(ResearchPaper paper)
    {
        _papers.Remove(paper);
    }
}
