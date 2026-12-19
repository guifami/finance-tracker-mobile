using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinanceTracker.Core.Transactions;

namespace FinanceTracker.Core.Screens;

/// <summary>Adds a transaction or changes one that exists.</summary>
public sealed partial class TransactionFormViewModel : ObservableObject
{
    private readonly ITransactionRepository _repository;
    private readonly INavigator _navigator;
    private readonly IDialogs _dialogs;
    private Transaction? _original;

    public TransactionFormViewModel(
        ITransactionRepository repository, INavigator navigator, IDialogs dialogs, TimeProvider time)
    {
        _repository = repository;
        _navigator = navigator;
        _dialogs = dialogs;
        Date = time.GetLocalNow().Date;
    }

    public string Title => IsEditing ? "Atualizar" : "Novo";

    public bool IsEditing => _original is not null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsExpense))]
    public partial bool IsIncome { get; set; } = true;

    public bool IsExpense
    {
        get => !IsIncome;
        set => IsIncome = !value;
    }

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial DateTime Date { get; set; }

    [ObservableProperty]
    public partial string Value { get; set; } = "";

    /// <summary>What has to be fixed before saving. Empty when there is nothing.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string Error { get; private set; } = "";

    public bool HasError => Error.Length > 0;

    public void Edit(Transaction transaction)
    {
        _original = transaction;
        IsIncome = transaction.Type == TransactionType.Income;
        Name = transaction.Name;
        Date = transaction.Date.ToDateTime(TimeOnly.MinValue);
        Value = Money.ToField(transaction.Value);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        Error = string.Join(Environment.NewLine, Errors(out var value));
        if (HasError)
        {
            return;
        }
        _repository.Save(new Transaction(
            _original?.Id ?? 0,
            IsIncome ? TransactionType.Income : TransactionType.Expense,
            Name.Trim(),
            DateOnly.FromDateTime(Date),
            value));
        await _navigator.CloseFormAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (_original is { } original && await _dialogs.ConfirmAsync($"Excluir {original.Name}?", "Não dá para desfazer."))
        {
            _repository.Delete(original);
            await _navigator.CloseFormAsync();
        }
    }

    [RelayCommand]
    private Task CloseAsync() => _navigator.CloseFormAsync();

    private List<string> Errors(out decimal value)
    {
        var errors = new List<string>();
        value = 0;
        if (string.IsNullOrWhiteSpace(Name))
        {
            errors.Add("Preencha o nome.");
        }
        if (string.IsNullOrWhiteSpace(Value))
        {
            errors.Add("Preencha o valor.");
        }
        else if (!Money.TryParse(Value, out value) || value <= 0)
        {
            errors.Add("Informe um valor maior que zero, como 45,90.");
        }
        return errors;
    }
}
