using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServiceApp.Models
{
    public enum OrderStatus
    {
        New,
        Diagnostics,
        InProgress,
        WaitingForParts,
        Ready,
        Released
    }

    public enum PaymentMethod
    {
        Cash
    }

    public enum OrderType
    {
        Standard,
        Urgent,
        Warranty
    }
}
