namespace TNTApp.Models;

public class QuestionModel
{
    public string Question { get; set; } = "";
    public string CorrectAnswer { get; set; } = "";
    public List<string> IncorrectAnswers { get; set; } = new();
}
