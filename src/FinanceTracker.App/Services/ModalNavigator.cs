using FinanceTracker.App.Pages;
using FinanceTracker.Core.Screens;
using FinanceTracker.Core.Transactions;

namespace FinanceTracker.App.Services;

/// <summary>Opens the form over the list.</summary>
public sealed class ModalNavigator(IServiceProvider services) : INavigator
{
    private static INavigation Navigation => Application.Current!.Windows[0].Navigation;

    public Task OpenFormAsync(Transaction? transaction)
    {
        var viewModel = services.GetRequiredService<TransactionFormViewModel>();
        if (transaction is not null)
        {
            viewModel.Edit(transaction);
        }
        return Navigation.PushModalAsync(new TransactionFormPage(viewModel));
    }

    public Task CloseFormAsync() => Navigation.PopModalAsync();
}
