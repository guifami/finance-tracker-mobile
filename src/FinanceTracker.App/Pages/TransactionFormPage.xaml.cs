using FinanceTracker.Core.Screens;

namespace FinanceTracker.App.Pages;

public partial class TransactionFormPage : ContentPage
{
    public TransactionFormPage(TransactionFormViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }
}
