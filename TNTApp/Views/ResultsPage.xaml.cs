using TNTApp.ViewModels;

namespace TNTApp.Views;

public partial class ResultsPage : ContentPage
{
    public ResultsPage(ResultsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
