using LiteDB;

namespace FinanceTracker.Core.Transactions;

/// <summary>Keeps everything in one file of the device.</summary>
/// <remarks>
/// The documents have the format of the first version of the app, so its file still opens.
/// They are converted here by hand, because that version saved the value as a double.
/// </remarks>
public sealed class LiteDbTransactionRepository : ITransactionRepository
{
    private readonly ILiteCollection<BsonDocument> _documents;

    public LiteDbTransactionRepository(ILiteDatabase database)
    {
        // A date without time is the same day everywhere.
        database.UtcDate = true;
        _documents = database.GetCollection("transactions", BsonAutoId.Int32);
        _documents.EnsureIndex("Date");
    }

    public event EventHandler? Changed;

    public IReadOnlyList<Transaction> GetAll() =>
        [.. _documents.FindAll().Select(ToTransaction).OrderByDescending(item => item.Date).ThenByDescending(item => item.Id)];

    public void Save(Transaction transaction)
    {
        var document = new BsonDocument
        {
            ["Type"] = transaction.Type.ToString(),
            ["Name"] = transaction.Name,
            ["Date"] = transaction.Date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            ["Value"] = transaction.Value,
        };
        if (transaction.Id == 0)
        {
            _documents.Insert(document);
        }
        else
        {
            _documents.Update(transaction.Id, document);
        }
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Delete(Transaction transaction)
    {
        _documents.Delete(transaction.Id);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private static Transaction ToTransaction(BsonDocument document) => new(
        document["_id"].AsInt32,
        Enum.Parse<TransactionType>(document["Type"].AsString),
        document["Name"].AsString,
        DateOnly.FromDateTime(document["Date"].AsDateTime),
        document["Value"].AsDecimal);
}
