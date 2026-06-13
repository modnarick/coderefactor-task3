using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class NotificationFacade
{
    public INotificationChannel Sms { get; set; }
    public INotificationChannel Email { get; set; }

    public NotificationFacade(INotificationChannel sms, INotificationChannel email)
    {
        Sms = sms;
        Email = email;
    }

    public void Notify(NotificationType type, string phone, string email, string title, string message)
    {
        switch (type)
        {
            case NotificationType.Sms:
                Sms.Send(phone, title, message);
                break;
            case NotificationType.Email:
                Email.Send(email, title, message);
                break;
            case NotificationType.Both:
                Sms.Send(phone, title, message);
                Email.Send(email, title, message);
                break;
        }
    }
}