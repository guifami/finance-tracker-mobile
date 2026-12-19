namespace FinanceTracker.Core.Transactions;

public sealed record Summary(decimal Income, decimal Expense)
{
    public decimal Balance => Income - Expense;

    public static Summary Of(IReadOnlyCollection<Transaction> transactions) =>
        new(Total(transactions, TransactionType.Income), Total(transactions, TransactionType.Expense));

    private static decimal Total(IEnumerable<Transaction> transactions, TransactionType type) =>
        transactions.Where(transaction => transaction.Type == type).Sum(transaction => transaction.Value);
}
