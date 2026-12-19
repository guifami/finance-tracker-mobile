using FinanceTracker.Core.Transactions;

namespace FinanceTracker.Core.Screens;

public interface INavigator
{
    /// <param name="transaction">Nothing when it is a new one.</param>
    Task OpenFormAsync(Transaction? transaction);

    Task CloseFormAsync();
}
