namespace ClinicHub.Clinical;

/// <summary>
/// Part A. An amount of money in one currency. Rules: never negative; adding money in another currency is refused;
/// two instances with the same amount and currency are equal. About 20 lines when done.
/// Throw ArgumentException for a bad value and InvalidOperationException for a mixed-currency sum.
/// </summary>
public sealed class Money
{
    public Money(decimal amount, string currency) => throw new NotImplementedException("Lab 5.4 Part A");

    public decimal Amount { get; }
    public string Currency { get; } = "";

    public Money Add(Money other) => throw new NotImplementedException("Lab 5.4 Part A");

    public static Money operator +(Money a, Money b) => a.Add(b);
}
