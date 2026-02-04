namespace TNTApp.Models;

public class QuestionItem
{
    public string Question { get; }
    public string CorrectAnswer { get; }
    public IList<string> Answers { get; }

    public string? SelectedAnswer { get; set; }
    public bool IsAnswered => !string.IsNullOrWhiteSpace(SelectedAnswer);

    public QuestionItem(string question, string correctAnswer, IList<string> answers)
    {
        Question = question;
        CorrectAnswer = correctAnswer;
        Answers = answers;
    }
}
