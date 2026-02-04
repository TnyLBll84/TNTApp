using TNTApp.ViewModels;

namespace TNTApp.Views;

public partial class QuizPage : ContentPage, IQueryAttributable
{
    private readonly QuizViewModel _vm;

    public QuizPage(QuizViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var amount = query.TryGetValue("Amount", out var a) ? (int)a : 10;

        int? categoryId = null;
        if (query.TryGetValue("CategoryId", out var cid))
            categoryId = cid as int?;

        var categoryName = query.TryGetValue("CategoryName", out var cn) ? cn as string : "Any";
        var difficulty = query.TryGetValue("Difficulty", out var d) ? d as string : "easy";
        var type = query.TryGetValue("Type", out var t) ? t as string : "multiple";

        _vm.SetQuery(amount, categoryId, categoryName, difficulty, type);
        await _vm.LoadAsync();
    }
}
