using System.Windows.Input;
using TNTApp.Models;
using TNTApp.Services;
using TNTApp.Views;

namespace TNTApp.ViewModels;

public class QuizViewModel : BaseViewModel
{
    private readonly ITriviaService _trivia;

    private int _amount = 10;
    private int? _categoryId = 9;
    private string _categoryName = "General Knowledge";
    private string _difficulty = "easy";
    private string _type = "multiple";

    private readonly List<QuestionItem> _questions = new();
    private int _index;

    private QuestionItem? _currentQuestion;
    public QuestionItem? CurrentQuestion
    {
        get => _currentQuestion;
        set
        {
            if (SetProperty(ref _currentQuestion, value))
            {
                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(QuestionNumber));
                ((Command)NextCommand).ChangeCanExecute();
            }
        }
    }

    private int _score;
    public int Score
    {
        get => _score;
        set => SetProperty(ref _score, value);
    }

    public int QuestionNumber => _questions.Count == 0 ? 0 : _index + 1;
    public int TotalQuestions => _questions.Count;

    public bool CanGoNext => CurrentQuestion?.IsAnswered == true;

    public ICommand SelectAnswerCommand { get; }
    public ICommand NextCommand { get; }

    public QuizViewModel(ITriviaService trivia)
    {
        _trivia = trivia;

        SelectAnswerCommand = new Command<string>(SelectAnswer);
        NextCommand = new Command(async () => await NextAsync(), () => CanGoNext);
    }

    public void SetQuery(int amount, int? categoryId, string? categoryName, string? difficulty, string? type)
    {
        _amount = amount <= 0 ? 10 : amount;
        _categoryId = categoryId;
        _categoryName = string.IsNullOrWhiteSpace(categoryName) ? "Any" : categoryName;
        _difficulty = string.IsNullOrWhiteSpace(difficulty) ? "" : difficulty;
        _type = string.IsNullOrWhiteSpace(type) ? "multiple" : type;
    }

    public async Task LoadAsync(CancellationToken ct = default)
    {
        try
        {
            IsBusy = true;

            _questions.Clear();
            _index = 0;
            Score = 0;

            var results = await _trivia.GetQuestionsAsync(_amount, _categoryId, _difficulty, _type, ct);

            foreach (var q in results)
            {
                var answers = new List<string>();

                if (_type == "boolean")
                {
                    answers.Add("True");
                    answers.Add("False");
                }
                else
                {
                    answers.Add(q.CorrectAnswer);
                    answers.AddRange(q.IncorrectAnswers);
                }

                answers = answers.OrderBy(_ => Guid.NewGuid()).ToList();
                _questions.Add(new QuestionItem(q.Question, q.CorrectAnswer, answers));
            }

            CurrentQuestion = _questions.Count > 0 ? _questions[0] : null;

            OnPropertyChanged(nameof(TotalQuestions));
            OnPropertyChanged(nameof(QuestionNumber));
            ((Command)NextCommand).ChangeCanExecute();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void SelectAnswer(string? answer)
    {
        if (CurrentQuestion == null || string.IsNullOrWhiteSpace(answer))
            return;

        CurrentQuestion.SelectedAnswer = answer;

        OnPropertyChanged(nameof(CanGoNext));
        ((Command)NextCommand).ChangeCanExecute();
    }

    private async Task NextAsync()
    {
        if (CurrentQuestion == null || string.IsNullOrWhiteSpace(CurrentQuestion.SelectedAnswer))
            return;

        if (CurrentQuestion.SelectedAnswer == CurrentQuestion.CorrectAnswer)
            Score++;

        _index++;

        if (_index >= _questions.Count)
        {
            await Shell.Current.GoToAsync(nameof(ResultsPage), new Dictionary<string, object>
            {
                { "Score", Score },
                { "Total", TotalQuestions },
                { "Amount", _amount },
                { "CategoryName", _categoryName },
                { "Difficulty", _difficulty },
                { "Type", _type }
            });

            return;
        }

        CurrentQuestion = _questions[_index];

        OnPropertyChanged(nameof(QuestionNumber));
        ((Command)NextCommand).ChangeCanExecute();
    }
}
