using System.Collections.ObjectModel;
using System.Windows.Input;
using TNTApp.Models;
using TNTApp.Views;

namespace TNTApp.ViewModels;

public class SetupViewModel : BaseViewModel
{
    public ObservableCollection<CategoryItem> Categories { get; } = new();

    int _questionAmount = 10;
    public int QuestionAmount
    {
        get => _questionAmount;
        set => SetProperty(ref _questionAmount, value);
    }

    CategoryItem? _selectedCategory;
    public CategoryItem? SelectedCategory
    {
        get => _selectedCategory;
        set => SetProperty(ref _selectedCategory, value);
    }

    bool _isEasy = true;
    public bool IsEasy { get => _isEasy; set { if (SetProperty(ref _isEasy, value)) SyncDifficultyFlags("easy"); } }

    bool _isMedium;
    public bool IsMedium { get => _isMedium; set { if (SetProperty(ref _isMedium, value)) SyncDifficultyFlags("medium"); } }

    bool _isHard;
    public bool IsHard { get => _isHard; set { if (SetProperty(ref _isHard, value)) SyncDifficultyFlags("hard"); } }

    bool _isMultipleChoice = true;
    public bool IsMultipleChoice { get => _isMultipleChoice; set { if (SetProperty(ref _isMultipleChoice, value)) SyncTypeFlags("multiple"); } }

    bool _isTrueFalse;
    public bool IsTrueFalse { get => _isTrueFalse; set { if (SetProperty(ref _isTrueFalse, value)) SyncTypeFlags("boolean"); } }

    public string DifficultyValue => IsEasy ? "easy" : IsMedium ? "medium" : "hard";
    public string TypeValue => IsMultipleChoice ? "multiple" : "boolean";

    public ICommand StartQuizCommand { get; }

    public SetupViewModel()
    {
        Categories.Add(new CategoryItem { Id = 9, Name = "General Knowledge" });
        Categories.Add(new CategoryItem { Id = 21, Name = "Sports" });
        Categories.Add(new CategoryItem { Id = 23, Name = "History" });

        SelectedCategory = Categories.First(c => c.Id == 9);

        StartQuizCommand = new Command(async () => await StartQuizAsync());
    }

    private void SyncDifficultyFlags(string difficulty)
    {
        if (difficulty == "easy") { _isMedium = false; _isHard = false; }
        if (difficulty == "medium") { _isEasy = false; _isHard = false; }
        if (difficulty == "hard") { _isEasy = false; _isMedium = false; }

        OnPropertyChanged(nameof(IsEasy));
        OnPropertyChanged(nameof(IsMedium));
        OnPropertyChanged(nameof(IsHard));
    }

    private void SyncTypeFlags(string type)
    {
        if (type == "multiple") { _isTrueFalse = false; }
        if (type == "boolean") { _isMultipleChoice = false; }

        OnPropertyChanged(nameof(IsMultipleChoice));
        OnPropertyChanged(nameof(IsTrueFalse));
    }

    private async Task StartQuizAsync()
    {
        await Shell.Current.GoToAsync(nameof(QuizPage), new Dictionary<string, object>
        {
            { "Amount", QuestionAmount },
            { "CategoryId", SelectedCategory?.Id },
            { "CategoryName", SelectedCategory?.Name ?? "Any" },
            { "Difficulty", DifficultyValue },
            { "Type", TypeValue }
        });
    }
}
