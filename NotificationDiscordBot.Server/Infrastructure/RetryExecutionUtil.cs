namespace NotificationDiscordBot.Server.Infrastructure;

public static class RetryExecutionUtil
{
    public static async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation, RetryOptions retryOptions)
    {
        if (operation == null)
        {
            throw new ArgumentNullException(nameof(operation));
        }

        if (retryOptions.MaxRetries < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(retryOptions.MaxRetries), "リトライ回数は1以上である必要があります。");
        }
        if (retryOptions.DelayMilliseconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(retryOptions.DelayMilliseconds), "遅延は0以上である必要があります。");
        }

        int attempt = 0;
        while (true)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex)
            {
                attempt++;
                if (attempt >= retryOptions.MaxRetries)
                {
                    throw;
                }

                await Task.Delay(retryOptions.DelayMilliseconds);
            }
        }
    }
}

public class RetryOptions
{
    public int MaxRetries { get; set; } = 3;
    public int DelayMilliseconds { get; set; } = 1000;
}
