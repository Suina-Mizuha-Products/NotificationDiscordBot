namespace NotificationDiscordBot.Server.Exceptions.Services.Twitch;

public class StreamDataNotReadyException : Exception
{
    public StreamDataNotReadyException()
    {
    }

    public StreamDataNotReadyException(string message)
        : base(message)
    {
    }

    public StreamDataNotReadyException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
