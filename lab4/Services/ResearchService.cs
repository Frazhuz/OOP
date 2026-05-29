using LibrarySystem.Models;
using LibrarySystem.Repositories;

namespace LibrarySystem.Services;

public sealed class ResearchService
{
    private readonly IResearchRepository _repository;

    public ResearchService(IResearchRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<Scientist> Scientists => _repository.GetScientists();

    public IReadOnlyList<Field> Fields => _repository.GetFields();

    public Scientist AddScientist(string fullName, string organization)
    {
        var normalizedFullName = fullName.Trim();
        var normalizedOrganization = organization.Trim();

        if (string.IsNullOrWhiteSpace(normalizedFullName))
        {
            throw new ArgumentException("Введите ФИО ученого.");
        }

        if (string.IsNullOrWhiteSpace(normalizedOrganization))
        {
            throw new ArgumentException("Введите организацию ученого.");
        }

        var exists = _repository.GetScientists().Any(scientist =>
            scientist.FullName.Equals(normalizedFullName, StringComparison.OrdinalIgnoreCase) &&
            scientist.Organization.Equals(normalizedOrganization, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            throw new ArgumentException("Такой ученый уже есть в справочнике.");
        }

        return _repository.AddScientist(normalizedFullName, normalizedOrganization);
    }

    public Field AddField(string name)
    {
        var normalizedName = name.Trim();

        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            throw new ArgumentException("Введите название области науки.");
        }

        var exists = _repository.GetFields().Any(field =>
            field.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            throw new ArgumentException("Такая область науки уже есть в справочнике.");
        }

        return _repository.AddField(normalizedName);
    }

    public IReadOnlyList<ResearchPaper> GetFilteredPapers(string? query, Scientist? scientist, Field? field)
    {
        var normalizedQuery = query?.Trim();
        IEnumerable<ResearchPaper> papers = _repository.GetResearchPapers();

        if (!string.IsNullOrWhiteSpace(normalizedQuery))
        {
            papers = papers.Where(paper =>
                paper.Title.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase) ||
                paper.Scientist.FullName.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase) ||
                paper.Scientist.Organization.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase) ||
                paper.Field.Name.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase) ||
                paper.Doi.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase));
        }

        if (scientist is not null)
        {
            papers = papers.Where(paper => paper.Scientist.Id == scientist.Id);
        }

        if (field is not null)
        {
            papers = papers.Where(paper => paper.Field.Id == field.Id);
        }

        return papers
            .OrderByDescending(paper => paper.CitationCount)
            .ThenBy(paper => paper.Title)
            .ToList();
    }

    public IReadOnlyList<ResearchPaperSummary> GetPaperSummaries(IEnumerable<ResearchPaper> papers)
    {
        return papers
            .Select(paper => new ResearchPaperSummary(
                paper.Title,
                paper.Scientist.FullName,
                paper.Field.Name,
                paper.PublicationYear,
                paper.CitationCount))
            .ToList();
    }

    public IReadOnlyList<FieldStatistics> GetFieldStatistics(IEnumerable<ResearchPaper> papers)
    {
        return papers
            .GroupBy(paper => paper.Field.Name)
            .Select(group => new FieldStatistics(
                group.Key,
                group.Count(),
                group.Sum(paper => paper.CitationCount),
                group.Average(paper => paper.CitationCount),
                group.Max(paper => paper.PublicationYear)))
            .OrderByDescending(statistics => statistics.TotalCitations)
            .ToList();
    }

    public ResearchPaper AddPaper(ResearchPaperInput input)
    {
        var validated = Validate(input);
        return _repository.AddResearchPaper(
            validated.Title,
            validated.Scientist,
            validated.Field,
            validated.PublicationYear,
            validated.CitationCount,
            validated.Doi);
    }

    public void UpdatePaper(ResearchPaper paper, ResearchPaperInput input)
    {
        var validated = Validate(input);
        _repository.UpdateResearchPaper(
            paper,
            validated.Title,
            validated.Scientist,
            validated.Field,
            validated.PublicationYear,
            validated.CitationCount,
            validated.Doi);
    }

    public void DeletePaper(ResearchPaper paper)
    {
        _repository.DeleteResearchPaper(paper);
    }

    private static ValidatedResearchPaperInput Validate(ResearchPaperInput input)
    {
        var title = input.Title.Trim();
        var doi = input.Doi.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Введите название научной работы.");
        }

        if (input.Scientist is null)
        {
            throw new ArgumentException("Выберите ученого.");
        }

        if (input.Field is null)
        {
            throw new ArgumentException("Выберите область науки.");
        }

        if (!int.TryParse(input.PublicationYear.Trim(), out var year))
        {
            throw new ArgumentException("Год публикации должен быть числом.");
        }

        if (year < 1900 || year > DateTime.Now.Year)
        {
            throw new ArgumentException($"Год публикации должен быть в диапазоне 1900-{DateTime.Now.Year}.");
        }

        if (!int.TryParse(input.CitationCount.Trim(), out var citationCount))
        {
            throw new ArgumentException("Количество цитирований должно быть числом.");
        }

        if (citationCount < 0)
        {
            throw new ArgumentException("Количество цитирований не может быть отрицательным.");
        }

        if (string.IsNullOrWhiteSpace(doi))
        {
            throw new ArgumentException("Введите DOI.");
        }

        return new ValidatedResearchPaperInput(title, input.Scientist, input.Field, year, citationCount, doi);
    }

    private sealed record ValidatedResearchPaperInput(
        string Title,
        Scientist Scientist,
        Field Field,
        int PublicationYear,
        int CitationCount,
        string Doi);
}
