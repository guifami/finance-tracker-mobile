using FinanceTracker.Core.Screens;

namespace FinanceTracker.App.Pages;

public partial class TransactionListPage : ContentPage
{
    public TransactionListPage(TransactionListViewModel viewModel)
    {
        ViewModel = viewModel;
        BindingContext = viewModel;
        InitializeComponent();
    }

    /// <summary>The lines of the list reach the commands from here.</summary>
    public TransactionListViewModel ViewModel { get; }
}
