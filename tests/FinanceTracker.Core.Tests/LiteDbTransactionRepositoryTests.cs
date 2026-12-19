using FinanceTracker.Core.Transactions;
using LiteDB;

namespace FinanceTracker.Core.Tests;

public sealed class LiteDbTransactionRepositoryTests : IDisposable
{
    private readonly Phone _phone = new();

    public void Dispose() => _phone.Dispose();

    [Fact]
    public void Newest_comes_first()
    {
        _phone.Add("Mercado", 320.45m, day: 5);
        _phone.Add("Salário", 2486.20m, TransactionType.Income, day: 30);
        _phone.Add("Cinema", 60, day: 5);

        Assert.Equal(["Salário", "Cinema", "Mercado"], _phone.Repository.GetAll().Select(item => item.Name));
    }

    [Fact]
    public void Saving_again_replaces_the_transaction()
    {
        var saved = _phone.Add("Mercado", 320.45m);
        var changed = saved with { Name = "Feira", Value = 80.10m };

        _phone.Repository.Save(changed);

        Assert.Equal(changed, Assert.Single(_phone.Repository.GetAll()));
    }

    [Fact]
    public void Every_change_is_announced()
    {
        var changes = 0;
        _phone.Repository.Changed += (_, _) => changes++;

        _phone.Repository.Delete(_phone.Add("Mercado", 320.45m));

        Assert.Equal(2, changes);
        Assert.Empty(_phone.Repository.GetAll());
    }

    [Fact]
    public void Works_without_anybody_listening()
    {
        using var database = new LiteDatabase(new MemoryStream());
        var repository = new LiteDbTransactionRepository(database);

        repository.Save(new Transaction(0, TransactionType.Income, "Pix", new DateOnly(2026, 1, 1), 1));
        repository.Delete(repository.GetAll()[0]);

        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void Opens_the_file_of_the_first_version()
    {
        using var file = new MemoryStream();
        using var database = new LiteDatabase(file);
        // Midnight in Brazil, with the value as a double.
        database.GetCollection("transactions", BsonAutoId.Int32).Insert(new BsonDocument
        {
            ["Type"] = "Expense",
            ["Name"] = "Headset Corsair",
            ["Date"] = new DateTime(2023, 3, 18, 3, 0, 0, DateTimeKind.Utc),
            ["Value"] = 639.9,
        });

        var transaction = Assert.Single(new LiteDbTransactionRepository(database).GetAll());

        Assert.Equal(
            new Transaction(1, TransactionType.Expense, "Headset Corsair", new DateOnly(2023, 3, 18), 639.9m), transaction);
    }
}
