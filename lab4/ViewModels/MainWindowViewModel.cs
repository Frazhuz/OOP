using LibrarySystem.Models;
using LibrarySystem.Repositories;
using LibrarySystem.Services;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;

namespace LibrarySystem.ViewModels;

public sealed class MainWindowViewModel : ReactiveObject
{
    private readonly ResearchService _researchService;
    private ResearchPaper? _editingPaper;
    private string _searchText = string.Empty;
    private Scientist? _filterScientist;
    private Field? _filterField;
    private ResearchPaper? _selectedPaper;
    private string _title = string.Empty;
    private Scientist? _selectedScientist;
    private Field? _selectedField;
    private string _publicationYear = string.Empty;
    private string _citationCount = string.Empty;
    private string _doi = string.Empty;
    private string _newScientistFullName = string.Empty;
    private string _newScientistOrganization = string.Empty;
    private string _newFieldName = string.Empty;
    private string _formTitle = "Добавление научной работы";
    private string _saveButtonText = "Добавить";
    private string _validationMessage = string.Empty;
    private string _statusMessage = "Готово";
    private string _selectedPaperDetails = "Научная работа не выбрана";

    public MainWindowViewModel()
        : this(new ResearchService(new InMemoryResearchRepository()))
    {
    }

    public MainWindowViewModel(ResearchService researchService)
    {
        _researchService = researchService;
        ReplaceItems(Scientists, _researchService.Scientists);
        ReplaceItems(Fields, _researchService.Fields);

        SaveCommand = ReactiveCommand.Create(Save);
        NewCommand = ReactiveCommand.Create(ClearForm);
        DeleteCommand = ReactiveCommand.Create(Delete);
        ResetFiltersCommand = ReactiveCommand.Create(ResetFilters);
        AddScientistCommand = ReactiveCommand.Create(AddScientist);
        AddFieldCommand = ReactiveCommand.Create(AddField);

        RefreshPapers();
    }

    public ObservableCollection<Scientist> Scientists { get; } = [];

    public ObservableCollection<Field> Fields { get; } = [];

    public ObservableCollection<ResearchPaper> Papers { get; } = [];

    public ObservableCollection<ResearchPaperSummary> PaperSummaries { get; } = [];

    public ObservableCollection<FieldStatistics> FieldStatistics { get; } = [];

    public ReactiveCommand<Unit, Unit> SaveCommand { get; }

    public ReactiveCommand<Unit, Unit> NewCommand { get; }

    public ReactiveCommand<Unit, Unit> DeleteCommand { get; }

    public ReactiveCommand<Unit, Unit> ResetFiltersCommand { get; }

    public ReactiveCommand<Unit, Unit> AddScientistCommand { get; }

    public ReactiveCommand<Unit, Unit> AddFieldCommand { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            this.RaiseAndSetIfChanged(ref _searchText, value);
            RefreshPapers();
        }
    }

    public Scientist? FilterScientist
    {
        get => _filterScientist;
        set
        {
            this.RaiseAndSetIfChanged(ref _filterScientist, value);
            RefreshPapers();
        }
    }

    public Field? FilterField
    {
        get => _filterField;
        set
        {
            this.RaiseAndSetIfChanged(ref _filterField, value);
            RefreshPapers();
        }
    }

    public ResearchPaper? SelectedPaper
    {
        get => _selectedPaper;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedPaper, value);
            if (value is not null)
            {
                LoadPaper(value);
            }
        }
    }

    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    public Scientist? SelectedScientist
    {
        get => _selectedScientist;
        set => this.RaiseAndSetIfChanged(ref _selectedScientist, value);
    }

    public Field? SelectedField
    {
        get => _selectedField;
        set => this.RaiseAndSetIfChanged(ref _selectedField, value);
    }

    public string PublicationYear
    {
        get => _publicationYear;
        set => this.RaiseAndSetIfChanged(ref _publicationYear, value);
    }

    public string CitationCount
    {
        get => _citationCount;
        set => this.RaiseAndSetIfChanged(ref _citationCount, value);
    }

    public string Doi
    {
        get => _doi;
        set => this.RaiseAndSetIfChanged(ref _doi, value);
    }

    public string NewScientistFullName
    {
        get => _newScientistFullName;
        set => this.RaiseAndSetIfChanged(ref _newScientistFullName, value);
    }

    public string NewScientistOrganization
    {
        get => _newScientistOrganization;
        set => this.RaiseAndSetIfChanged(ref _newScientistOrganization, value);
    }

    public string NewFieldName
    {
        get => _newFieldName;
        set => this.RaiseAndSetIfChanged(ref _newFieldName, value);
    }

    public string FormTitle
    {
        get => _formTitle;
        private set => this.RaiseAndSetIfChanged(ref _formTitle, value);
    }

    public string SaveButtonText
    {
        get => _saveButtonText;
        private set => this.RaiseAndSetIfChanged(ref _saveButtonText, value);
    }

    public string ValidationMessage
    {
        get => _validationMessage;
        private set => this.RaiseAndSetIfChanged(ref _validationMessage, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
    }

    public string SelectedPaperDetails
    {
        get => _selectedPaperDetails;
        private set => this.RaiseAndSetIfChanged(ref _selectedPaperDetails, value);
    }

    private void RefreshPapers(ResearchPaper? selectedPaper = null)
    {
        var papers = _researchService.GetFilteredPapers(SearchText, FilterScientist, FilterField);
        ReplaceItems(Papers, papers);
        ReplaceItems(PaperSummaries, _researchService.GetPaperSummaries(papers));
        ReplaceItems(FieldStatistics, _researchService.GetFieldStatistics(papers));

        if (selectedPaper is not null)
        {
            SelectedPaper = Papers.FirstOrDefault(paper => paper.Id == selectedPaper.Id);
        }

        StatusMessage = $"Найдено работ: {papers.Count}";
    }

    private void LoadPaper(ResearchPaper paper)
    {
        _editingPaper = paper;
        FormTitle = "Редактирование научной работы";
        SaveButtonText = "Сохранить";
        ValidationMessage = string.Empty;

        Title = paper.Title;
        SelectedScientist = paper.Scientist;
        SelectedField = paper.Field;
        PublicationYear = paper.PublicationYear.ToString();
        CitationCount = paper.CitationCount.ToString();
        Doi = paper.Doi;
        SelectedPaperDetails =
            $"{paper.Title}\nУченый: {paper.Scientist.FullName}\nОрганизация: {paper.Scientist.Organization}\nОбласть: {paper.Field.Name}\nГод: {paper.PublicationYear}\nЦитирований: {paper.CitationCount}\nDOI: {paper.Doi}";
    }

    private void Save()
    {
        try
        {
            var input = new ResearchPaperInput(
                Title,
                SelectedScientist,
                SelectedField,
                PublicationYear,
                CitationCount,
                Doi);

            if (_editingPaper is null)
            {
                var addedPaper = _researchService.AddPaper(input);
                RefreshPapers(addedPaper);
                StatusMessage = $"Добавлена работа: {addedPaper.Title}";
            }
            else
            {
                _researchService.UpdatePaper(_editingPaper, input);
                RefreshPapers(_editingPaper);
                StatusMessage = $"Сохранены изменения: {_editingPaper.Title}";
            }

            ValidationMessage = string.Empty;
        }
        catch (ArgumentException exception)
        {
            ValidationMessage = exception.Message;
            StatusMessage = "Исправьте данные формы.";
        }
    }

    private void Delete()
    {
        var paper = SelectedPaper ?? _editingPaper;
        if (paper is null)
        {
            ValidationMessage = "Выберите научную работу для удаления.";
            return;
        }

        _researchService.DeletePaper(paper);
        ClearForm();
        RefreshPapers();
        StatusMessage = $"Удалена работа: {paper.Title}";
    }

    private void AddScientist()
    {
        try
        {
            var scientist = _researchService.AddScientist(NewScientistFullName, NewScientistOrganization);
            Scientists.Add(scientist);
            SelectedScientist = scientist;
            NewScientistFullName = string.Empty;
            NewScientistOrganization = string.Empty;
            ValidationMessage = string.Empty;
            StatusMessage = $"Добавлен ученый: {scientist.FullName}";
        }
        catch (ArgumentException exception)
        {
            ValidationMessage = exception.Message;
            StatusMessage = "Исправьте данные справочника.";
        }
    }

    private void AddField()
    {
        try
        {
            var field = _researchService.AddField(NewFieldName);
            Fields.Add(field);
            SelectedField = field;
            NewFieldName = string.Empty;
            ValidationMessage = string.Empty;
            StatusMessage = $"Добавлена область науки: {field.Name}";
        }
        catch (ArgumentException exception)
        {
            ValidationMessage = exception.Message;
            StatusMessage = "Исправьте данные справочника.";
        }
    }

    private void ResetFilters()
    {
        SearchText = string.Empty;
        FilterScientist = null;
        FilterField = null;
        RefreshPapers();
    }

    private void ClearForm()
    {
        _editingPaper = null;
        SelectedPaper = null;
        FormTitle = "Добавление научной работы";
        SaveButtonText = "Добавить";
        ValidationMessage = string.Empty;
        SelectedPaperDetails = "Научная работа не выбрана";
        Title = string.Empty;
        SelectedScientist = null;
        SelectedField = null;
        PublicationYear = string.Empty;
        CitationCount = string.Empty;
        Doi = string.Empty;
        StatusMessage = "Форма очищена.";
    }

    private static void ReplaceItems<T>(ObservableCollection<T> collection, IEnumerable<T> items)
    {
        collection.Clear();
        foreach (var item in items)
        {
            collection.Add(item);
        }
    }
}
