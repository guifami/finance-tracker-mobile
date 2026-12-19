using FinanceTracker.Core.Screens;
using FinanceTracker.Core.Transactions;
using LiteDB;

namespace FinanceTracker.Core.Tests;

/// <summary>Everything that the screens need, with a real database in memory.</summary>
public sealed class Phone : INavigator, IDialogs, IDisposable
{
    private readonly LiteDatabase _database = new(new MemoryStream());

    public Phone()
    {
        Repository = new LiteDbTransactionRepository(_database);
        List = new TransactionListViewModel(Repository, this, this);
    }

    public ITransactionRepository Repository { get; }

    public TransactionListViewModel List { get; }

    /// <summary>The form that is open, if any.</summary>
    public TransactionFormViewModel? Form { get; private set; }

    /// <summary>The answer of the person to every question.</summary>
    public bool Answer { get; set; } = true;

    public string? Question { get; private set; }

    public Transaction Add(string name, decimal value, TransactionType type = TransactionType.Expense, int day = 10)
    {
        Repository.Save(new Transaction(0, type, name, new DateOnly(2026, 1, day), value));
        return Repository.GetAll().Single(transaction => transaction.Name == name);
    }

    public Task OpenFormAsync(Transaction? transaction)
    {
        Form = new TransactionFormViewModel(Repository, this, this, new TwentiethOfJanuary());
        if (transaction is not null)
        {
            Form.Edit(transaction);
        }
        return Task.CompletedTask;
    }

    public Task CloseFormAsync()
    {
        Form = null;
        return Task.CompletedTask;
    }

    public Task<bool> ConfirmAsync(string title, string message)
    {
        Question = title;
        return Task.FromResult(Answer);
    }

    public void Dispose() => _database.Dispose();

    private sealed class TwentiethOfJanuary : TimeProvider
    {
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        public override DateTimeOffset GetUtcNow() => new(2026, 1, 20, 18, 30, 0, TimeSpan.Zero);
    }
}
