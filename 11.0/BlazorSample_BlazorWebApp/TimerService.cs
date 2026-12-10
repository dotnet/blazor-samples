namespace BlazorSample;

public class TimerService(NotifierService notifier, 
    ILogger<TimerService> logger) : IDisposable
{
    private int elapsedCount;
    private static readonly TimeSpan heartbeatTickRate = TimeSpan.FromSeconds(5);
    private readonly ILogger<TimerService> logger = logger;
    private readonly NotifierService notifier = notifier;
    private readonly object timerLock = new();
    private PeriodicTimer? timer;

    public async Task Start()
    {
        PeriodicTimer currentTimer;

        lock (timerLock)
        {
            if (timer is not null)
            {
                return;
            }

            currentTimer = timer = new(heartbeatTickRate);
        }

        logger.LogInformation("Started");

        using (currentTimer)
        {
            // Use the loop's own timer so that a Stop or restart that replaces 
            // the field never affects this loop.
            while (await currentTimer.WaitForNextTickAsync())
            {
                elapsedCount += 1;
                await notifier.Update("elapsedCount", elapsedCount);
                logger.LogInformation("ElapsedCount {Count}", elapsedCount);
            }
        }
    }

    public void Stop()
    {
        lock (timerLock)
        {
            if (timer is not null)
            {
                timer.Dispose();
                timer = null;
                logger.LogInformation("Stopped");
            }
        }
    }

    public void Dispose()
    {
        Stop();

        // The following prevents derived types that introduce a
        // finalizer from needing to re-implement IDisposable.
        GC.SuppressFinalize(this);
    }
}
