using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AutoServiceApp.Services;

public interface INotificationChannel
{
    void Send(string recipient, string subject, string message);
    List<string> Log { get; }
}