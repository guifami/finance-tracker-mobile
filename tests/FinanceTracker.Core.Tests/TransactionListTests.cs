using FinanceTracker.Core.Transactions;

namespace FinanceTracker.Core.Tests;

public sealed class TransactionListTests : IDisposable
{
    private readonly Phone _phone = new();

    public void Dispose() => _phone.Dispose();

    [Fact]
    public void Shows_each_transaction_and_the_balance()
    {
        _phone.Add("salário", 2486.20m, TransactionType.Income, day: 11);
        _phone.Add("Faculdade", 1730.39m);

        var list = _phone.List;

        Assert.Equal(["R$ 2.486,20", "- R$ 1.730,39"], list.Items.Select(item => Plain(item.Value)));
        Assert.Equal(("salário", "11/01/2026", "S", true), (list.Items[0].Name, list.Items[0].Date, list.Items[0].Initial, list.Items[0].IsIncome));
        Assert.Equal(("R$ 755,81", "R$ 2.486,20", "R$ 1.730,39"), (Plain(list.Balance), Plain(list.Income), Plain(list.Expense)));
    }

    [Fact]
    public void Starts_empty()
    {
        Assert.Empty(_phone.List.Items);
        Assert.Equal("R$ 0,00", Plain(_phone.List.Balance));
    }

    [Fact]
    public void Same_name_always_has_the_same_color()
    {
        _phone.Add("Mercado", 1);
        var color = _phone.List.Items[0].Color;

        _phone.Add("Padaria", 1);

        Assert.Equal(color, _phone.List.Items.Single(item => item.Name == "Mercado").Color);
    }

    [Fact]
    public async Task Opens_the_form_empty_or_with_the_transaction()
    {
        _phone.Add("Mercado", 320.45m);

        await _phone.List.AddCommand.ExecuteAsync(null);
        Assert.Equal(("Novo", false, ""), (_phone.Form!.Title, _phone.Form.IsEditing, _phone.Form.Name));

        await _phone.List.EditCommand.ExecuteAsync(_phone.List.Items[0]);
        Assert.Equal(("Atualizar", true, "Mercado"), (_phone.Form.Title, _phone.Form.IsEditing, _phone.Form.Name));
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    public async Task Asks_before_deleting(bool answer, int left)
    {
        _phone.Add("Mercado", 320.45m);
        _phone.Answer = answer;

        await _phone.List.DeleteCommand.ExecuteAsync(_phone.List.Items[0]);

        Assert.Equal("Excluir Mercado?", _phone.Question);
        Assert.Equal(left, _phone.List.Items.Count);
    }

    private static string Plain(string money) => money.Replace('\u00a0', ' ');
}
