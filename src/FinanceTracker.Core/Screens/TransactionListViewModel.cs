using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTracker.Core.Transactions;

namespace FinanceTracker.Core.Screens;

public sealed partial class TransactionListViewModel : ObservableObject
{
    private readonly ITransactionRepository _repository;
    private readonly INavigator _navigator;
    private readonly IDialogs _dialogs;

    public TransactionListViewModel(ITransactionRepository repository, INavigator navigator, IDialogs dialogs)
    {
        _repository = repository;
        _navigator = navigator;
        _dialogs = dialogs;
        _repository.Changed += (_, _) => Load();
        Load();
    }

    [ObservableProperty]
    public partial IReadOnlyList<TransactionItem> Items { get; private set; } = [];

    [ObservableProperty]
    public partial string Balance { get; private set; } = "";

    [ObservableProperty]
    public partial string Income { get; private set; } = "";

    [ObservableProperty]
    public partial string Expense { get; private set; } = "";

    [RelayCommand]
    private Task AddAsync() => _navigator.OpenFormAsync(null);

    [RelayCommand]
    private Task EditAsync(TransactionItem item) => _navigator.OpenFormAsync(item.Transaction);

    [RelayCommand]
    private async Task DeleteAsync(TransactionItem item)
    {
        if (await _dialogs.ConfirmAsync($"Excluir {item.Name}?", "Não dá para desfazer."))
        {
            _repository.Delete(item.Transaction);
        }
    }

    private void Load()
    {
        var transactions = _repository.GetAll();
        var summary = Summary.Of(transactions);
        Items = [.. transactions.Select(transaction => new TransactionItem(transaction))];
        Balance = Money.Format(summary.Balance);
        Income = Money.Format(summary.Income);
        Expense = Money.Format(summary.Expense);
    }
}
