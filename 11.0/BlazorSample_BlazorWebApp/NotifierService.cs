namespace BlazorSample;

public class NotifierService
{
    public async Task Update(string key, int value)
    {
        if (Notify is { } notify)
        {
            await notify.Invoke(key, value);
        }
    }

    public event Func<string, int, Task>? Notify;
}
