namespace SmartX.Api.Services;


public class TelemetryProcessorService : BackgroundService
{
    private const int BatchSize = 10;

    private readonly StreamEngine _engine;
    private readonly TimeSpan _disconnectAfter;

    public TelemetryProcessorService(StreamEngine engine, IConfiguration configuration)
    {
        _engine = engine;
        var seconds = configuration.GetValue<int?>("Stream:DisconnectAfterSeconds") ?? 20;
        _disconnectAfter = TimeSpan.FromSeconds(Math.Max(5, seconds));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var lastWatchdog = DateTime.UtcNow;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _engine.ProcessPending(BatchSize);

                if ((DateTime.UtcNow - lastWatchdog).TotalSeconds >= 1)
                {
                    _engine.RunWatchdog(_disconnectAfter);
                    lastWatchdog = DateTime.UtcNow;
                }
            }
            catch (Exception ex)
            {
                // A bad packet must never kill the pipeline.
                Console.WriteLine($"[processor] {ex.Message}");
            }

            try
            {
                await Task.Delay(100, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}
