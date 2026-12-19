using FinanceTracker.Core.Screens;

namespace FinanceTracker.App.Services;

public sealed class Dialogs : IDialogs
{
    public Task<bool> ConfirmAsync(string title, string message)
    {
        var window = Application.Current!.Windows[0];
        var page = window.Navigation.ModalStack is [.., var form] ? form : window.Page!;
        return page.DisplayAlertAsync(title, message, "Excluir", "Cancelar");
    }
}
