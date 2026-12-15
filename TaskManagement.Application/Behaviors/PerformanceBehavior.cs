using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace TaskManagement.Application.Behaviors;

internal sealed class PerformanceBehavior<TRequest, TResponse>(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private const int SlowRequestThresholdMs = 500;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var startTimestamp = Stopwatch.GetTimestamp();

        var response = await next(cancellationToken);

        var elapsedMs = Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;
        if (elapsedMs > SlowRequestThresholdMs)
        {
            logger.LogWarning(
                "Request i ngadaltë: {RequestName} zgjati {ElapsedMs:0.0} ms (kufiri {ThresholdMs} ms)",
                typeof(TRequest).Name, elapsedMs, SlowRequestThresholdMs);
        }

        return response;
    }
}
