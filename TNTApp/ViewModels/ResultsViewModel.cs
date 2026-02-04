namespace TNTApp.ViewModels;

[QueryProperty(nameof(Score), "Score")]
[QueryProperty(nameof(Total), "Total")]
[QueryProperty(nameof(Amount), "Amount")]
[QueryProperty(nameof(CategoryName), "CategoryName")]
[QueryProperty(nameof(Difficulty), "Difficulty")]
[QueryProperty(nameof(Type), "Type")]
public class ResultsViewModel : BaseViewModel
{
    int _score;
    public int Score { get => _score; set => SetProperty(ref _score, value); }

    int _total;
    public int Total { get => _total; set => SetProperty(ref _total, value); }

    int _amount;
    public int Amount { get => _amount; set => SetProperty(ref _amount, value); }

    string _categoryName = "Any";
    public string CategoryName { get => _categoryName; set => SetProperty(ref _categoryName, value); }

    string _difficulty = "easy";
    public string Difficulty { get => _difficulty; set => SetProperty(ref _difficulty, value); }

    string _type = "multiple";
    public string Type { get => _type; set => SetProperty(ref _type, value); }

    public string DifficultyDisplay =>
        string.IsNullOrWhiteSpace(Difficulty) ? "Any"
        : char.ToUpper(Difficulty[0]) + Difficulty[1..].ToLower();

    public string TypeDisplay =>
        string.Equals(Type, "boolean", StringComparison.OrdinalIgnoreCase) ? "T/F" : "Multiple Choice";
}
