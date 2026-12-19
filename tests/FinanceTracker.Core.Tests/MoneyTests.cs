namespace FinanceTracker.Core.Tests;

public class MoneyTests
{
    [Theory]
    [InlineData("1200", 1200)]
    [InlineData(" 45,9 ", 45.9)]
    [InlineData("1.200,50", 1200.5)]
    [InlineData("1.200", 1200)]
    [InlineData("1200.50", 1200.5)]
    [InlineData("0.5", 0.5)]
    [InlineData("1.200.300", 1200300)]
    public void Understands_the_ways_of_writing_an_amount(string text, decimal expected)
    {
        Assert.True(Money.TryParse(text, out var value));
        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("dez")]
    [InlineData("-5")]
    [InlineData("1,2,3,x")]
    public void Refuses_what_is_not_an_amount(string text) => Assert.False(Money.TryParse(text, out _));

    [Fact]
    public void Writes_amounts_in_reais()
    {
        Assert.Equal("R$ 1.200,50", Money.Format(1200.5m).Replace('\u00a0', ' '));
        Assert.Equal("1200,50", Money.ToField(1200.5m));
    }
}
