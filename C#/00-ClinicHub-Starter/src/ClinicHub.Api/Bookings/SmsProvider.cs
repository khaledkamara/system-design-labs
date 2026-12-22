namespace ClinicHub.Api.Bookings;

/// <summary>
/// Stands in for the outside SMS provider's HTTP API. Like a real one, it is slow and sometimes fails:
/// each call waits between Sms:MinDelayMs and Sms:MaxDelayMs, and fails at the rate Sms:FailureRate.
/// </summary>
public class SmsProvider(IConfiguration config)
{
    public List<(string Phone, string Text)> Sent { get; } = [];

    public async Task SendAsync(string phone, string text)
    {
        var min = config.GetValue("Sms:MinDelayMs", 300);
        var max = config.GetValue("Sms:MaxDelayMs", 1200);
        await Task.Delay(Random.Shared.Next(min, Math.Max(min, max) + 1));
        if (Random.Shared.NextDouble() < config.GetValue("Sms:FailureRate", 0.1))
            throw new HttpRequestException("SMS provider: 503 Service Unavailable");
        lock (Sent) Sent.Add((phone, text));
    }
}
