namespace AutoServiceApp.Services;

public class EmailSender : INotificationChannel
{
    private readonly List<string> _log = new();
    public List<string> Log => _log;

    public void Send(string recipient, string subject, string message)
    {
        _log.Add($"EMAIL {DateTime.Now:g} -> {recipient}: {subject} {message}");
    }
}