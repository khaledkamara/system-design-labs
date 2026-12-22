namespace ClinicHub.Clinical.Tests;

/// <summary>Part A's rules. These fail until Money is written.</summary>
public class MoneyTests
{
    [Fact]
    public void Money_is_never_negative() =>
        Assert.Throws<ArgumentException>(() => new Money(-1m, "EGP"));

    [Fact]
    public void Money_in_one_currency_adds_up()
    {
        var total = new Money(150m, "EGP") + new Money(50m, "EGP");
        Assert.Equal(200m, total.Amount);
        Assert.Equal("EGP", total.Currency);
    }

    [Fact]
    public void Money_in_two_currencies_does_not_add() =>
        Assert.Throws<InvalidOperationException>(() => new Money(10m, "EGP") + new Money(10m, "SAR"));

    [Fact]
    public void Same_amount_and_currency_are_equal()
    {
        Assert.Equal(new Money(99.50m, "EGP"), new Money(99.50m, "EGP"));
        Assert.True(new Money(99.50m, "EGP") == new Money(99.50m, "EGP"));
        Assert.NotEqual(new Money(99.50m, "EGP"), new Money(99.50m, "SAR"));
    }
}
