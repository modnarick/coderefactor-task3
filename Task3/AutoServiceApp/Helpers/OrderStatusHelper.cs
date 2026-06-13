using AutoServiceApp.Models;

namespace AutoServiceApp.Helpers;

public class OrderStatusHelper
{
    public IReadOnlyList<OrderStatus> CommonStatuses { get; } = new List<OrderStatus>
    {
        OrderStatus.New,
        OrderStatus.Diagnostics,
        OrderStatus.InProgress,
        OrderStatus.WaitingForParts,
        OrderStatus.Ready,
        OrderStatus.Released
    };

    public void MarkStatus(RepairOrder order, string status)
    {
        order.Status = status;
        order.StatusHistory.Add($"{DateTime.Now:g}: status changed to {status}");
        if (status == "Ready")
            order.CompletedAt = DateTime.Now;
    }
}
