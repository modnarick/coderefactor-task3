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

    public void MarkStatus(RepairOrder order, OrderStatus status)
    {
        order.Status = status;
        order.AddStatusHistory($"{DateTime.Now:g}: status changed to {status}");
        if (status == OrderStatus.Ready)
            order.CompletedAt = DateTime.Now;
    }
}
