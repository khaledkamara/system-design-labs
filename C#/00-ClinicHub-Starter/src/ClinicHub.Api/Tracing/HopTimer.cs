using System.Diagnostics;

namespace ClinicHub.Api.Tracing;

/// <summary>
/// Records how long each hop of a request takes (database calls, the SMS provider) and returns them in the
/// Server-Timing response header, so you can see where the patient's wait goes (Lab 1.1).
/// </summary>
public sealed class HopTimer
{
    private readonly List<(string Name, double Ms)> _hops = [];
    public IReadOnlyList<(string Name, double Ms)> Hops => _hops;

    public async Task<T> Time<T>(string name, Func<Task<T>> hop)
    {
        var watch = Stopwatch.StartNew();
        try { return await hop(); }
        finally { _hops.Add((name, watch.Elapsed.TotalMilliseconds)); }
    }

    public async Task Time(string name, Func<Task> hop)
    {
        var watch = Stopwatch.StartNew();
        try { await hop(); }
        finally { _hops.Add((name, watch.Elapsed.TotalMilliseconds)); }
    }
}

public static class HopTimerMiddleware
{
    public static IApplicationBuilder UseHopTimer(this IApplicationBuilder app) => app.Use(async (context, next) =>
    {
        var timer = context.RequestServices.GetRequiredService<HopTimer>();
        var total = Stopwatch.StartNew();
        context.Response.OnStarting(() =>
        {
            var parts = timer.Hops.Select((h, i) => $"hop{i + 1};desc=\"{h.Name}\";dur={h.Ms:0.0}")
                .Append($"total;dur={total.Elapsed.TotalMilliseconds:0.0}");
            context.Response.Headers["Server-Timing"] = string.Join(", ", parts);
            return Task.CompletedTask;
        });
        await next(context);
        if (timer.Hops.Count > 0)
        {
            var log = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("ClinicHub.Trace");
            log.LogInformation("{Method} {Path} took {Total:0} ms: {Hops}", context.Request.Method, context.Request.Path,
                total.Elapsed.TotalMilliseconds, string.Join(" | ", timer.Hops.Select(h => $"{h.Name} {h.Ms:0} ms")));
        }
    });
}
