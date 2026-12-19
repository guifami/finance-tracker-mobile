namespace FinanceTracker.Core.Screens;

public interface IDialogs
{
    Task<bool> ConfirmAsync(string title, string message);
}
