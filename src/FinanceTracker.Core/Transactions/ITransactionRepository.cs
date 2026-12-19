namespace FinanceTracker.Core.Transactions;

public interface ITransactionRepository
{
    /// <summary>Tells the screens that the list is different.</summary>
    event EventHandler? Changed;

    /// <summary>The newest first.</summary>
    IReadOnlyList<Transaction> GetAll();

    /// <summary>Adds the transaction, or replaces the one with the same id.</summary>
    void Save(Transaction transaction);

    void Delete(Transaction transaction);
}
