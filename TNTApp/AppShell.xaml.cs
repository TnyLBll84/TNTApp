using TNTApp.Views;

namespace TNTApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Global routes for navigation from Setup -> Quiz -> Results
        Routing.RegisterRoute(nameof(QuizPage), typeof(QuizPage));
        Routing.RegisterRoute(nameof(ResultsPage), typeof(ResultsPage));
    }
}
