using FinanceTracker.Core.Screens;
using FinanceTracker.Core.Transactions;

namespace FinanceTracker.Core.Tests;

public sealed class TransactionFormTests : IDisposable
{
    private readonly Phone _phone = new();

    public void Dispose() => _phone.Dispose();

    [Fact]
    public async Task Adds_a_transaction_and_closes()
    {
        var form = await OpenAsync();
        Assert.Equal((true, new DateTime(2026, 1, 20)), (form.IsIncome, form.Date));

        form.IsExpense = true;
        Assert.Equal((false, true), (form.IsIncome, form.IsExpense));
        form.Name = " Mercado ";
        form.Value = "320,45";
        await form.SaveCommand.ExecuteAsync(null);

        Assert.Null(_phone.Form);
        Assert.Equal(
            new Transaction(1, TransactionType.Expense, "Mercado", new DateOnly(2026, 1, 20), 320.45m),
            Assert.Single(_phone.Repository.GetAll()));
    }

    [Fact]
    public async Task Changes_a_transaction()
    {
        var saved = _phone.Add("Pix", 1200, TransactionType.Income);
        var form = await OpenAsync(saved);
        Assert.Equal((true, "Pix", "1200,00"), (form.IsIncome, form.Name, form.Value));

        form.Date = new DateTime(2026, 2, 1);
        form.Value = "1.250,00";
        await form.SaveCommand.ExecuteAsync(null);

        Assert.Equal(
            saved with { Date = new DateOnly(2026, 2, 1), Value = 1250 }, Assert.Single(_phone.Repository.GetAll()));
    }

    [Theory]
    [InlineData("", "", "Preencha o nome.|Preencha o valor.")]
    [InlineData("  ", "10", "Preencha o nome.")]
    [InlineData("Mercado", "dez", "Informe um valor maior que zero, como 45,90.")]
    [InlineData("Mercado", "0", "Informe um valor maior que zero, como 45,90.")]
    public async Task Explains_what_is_missing(string name, string value, string expected)
    {
        var form = await OpenAsync();
        form.Name = name;
        form.Value = value;

        await form.SaveCommand.ExecuteAsync(null);

        Assert.True(form.HasError);
        Assert.Equal(expected.Split('|'), form.Error.Split(Environment.NewLine));
        Assert.Same(form, _phone.Form);
        Assert.Empty(_phone.Repository.GetAll());
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    public async Task Deletes_only_after_the_answer(bool answer, int left)
    {
        var form = await OpenAsync(_phone.Add("Mercado", 320.45m));
        _phone.Answer = answer;

        await form.DeleteCommand.ExecuteAsync(null);

        Assert.Equal(left, _phone.Repository.GetAll().Count);
        Assert.Equal(answer, _phone.Form is null);
    }

    [Fact]
    public async Task New_transaction_has_nothing_to_delete()
    {
        var form = await OpenAsync();

        await form.DeleteCommand.ExecuteAsync(null);

        Assert.Null(_phone.Question);
    }

    [Fact]
    public async Task Closes_without_saving()
    {
        var form = await OpenAsync();
        form.Name = "Mercado";

        await form.CloseCommand.ExecuteAsync(null);

        Assert.Null(_phone.Form);
        Assert.Empty(_phone.Repository.GetAll());
    }

    private async Task<TransactionFormViewModel> OpenAsync(Transaction? transaction = null)
    {
        await _phone.OpenFormAsync(transaction);
        return _phone.Form!;
    }
}
