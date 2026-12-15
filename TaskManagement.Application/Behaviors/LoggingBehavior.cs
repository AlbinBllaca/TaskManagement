using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using TaskManagement.Application.Common.Results;

namespace TaskManagement.Application.Behaviors;

internal sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Logojmë vetëm emrin e request-it, jo përmbajtjen (mund të ketë të dhëna personale)
        var requestName = typeof(TRequest).Name;
        logger.LogInformation("Duke përpunuar {RequestName}", requestName);

        var startTimestamp = Stopwatch.GetTimestamp();

        try
        {
            var response = await next(cancellationToken);
            var elapsedMs = Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;

            if (response is Result { IsSuccess: false } failedResult)
            {
                logger.LogWarning(
                    "{RequestName} dështoi me {ErrorCode} pas {ElapsedMs:0.0} ms",
                    requestName, failedResult.Error?.Code, elapsedMs);
            }
            else
            {
                logger.LogInformation(
                    "{RequestName} përfundoi me sukses në {ElapsedMs:0.0} ms",
                    requestName, elapsedMs);
            }

            return response;
        }
        catch (Exception exception)
        {
            var elapsedMs = Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;
            logger.LogWarning(
                "{RequestName} hodhi {ExceptionType} pas {ElapsedMs:0.0} ms",
                requestName, exception.GetType().Name, elapsedMs);
            throw;
        }
    }
}
