namespace AutoServiceApp.Services;

public class SmsNotifier : INotificationChannel
{
    private readonly List<string> _log = new();
    public List<string> Log => _log;

    public void Send(string recipient, string subject, string message)
    {
        _log.Add($"SMS {DateTime.Now:g} -> {recipient}: {message}");
    }
}