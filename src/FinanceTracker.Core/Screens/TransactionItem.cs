using System.Globalization;
using FinanceTracker.Core.Transactions;

namespace FinanceTracker.Core.Screens;

/// <summary>A line of the list.</summary>
public sealed record TransactionItem(Transaction Transaction)
{
    private static readonly string[] Colors = ["#F7B548", "#7BDDEF", "#A7CBF6", "#DEEF75", "#F4A6A0", "#CDB8F2"];

    public string Name => Transaction.Name;

    public string Date => Transaction.Date.ToString("dd/MM/yyyy", Money.Culture);

    public bool IsIncome => Transaction.Type == TransactionType.Income;

    public string Value => IsIncome ? Money.Format(Transaction.Value) : $"- {Money.Format(Transaction.Value)}";

    public string Initial => StringInfo.GetNextTextElement(Name).ToUpper(Money.Culture);

    /// <summary>The same name always has the same color.</summary>
    public string Color => Colors[Name.Sum(letter => letter) % Colors.Length];
}
