namespace FinanceTracker.Core.Transactions;

/// <param name="Id">Zero until the database creates it.</param>
/// <param name="Value">Always positive. The type says if it comes in or goes out.</param>
public sealed record Transaction(int Id, TransactionType Type, string Name, DateOnly Date, decimal Value);
