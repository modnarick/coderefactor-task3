using AutoServiceApp.Helpers;
using AutoServiceApp.Models;
using AutoServiceApp.Storage;
using System.Text;

namespace AutoServiceApp.Services;

public class OrderService
{
    private const decimal PartMarkupRate = 1.50m;
    private const decimal PartsCostMultiplier = 1.20m;
    private const decimal CardSurchargeRate = 0.05m;
    private const decimal MultiCarDiscountRate = 0.10m;
    private const decimal CompletionFee = 500m;
    private const decimal LargeOrderDiscountRate = 0.15m;
    private const decimal LargeOrderThreshold = 10000m;
    private const int MultiCarThreshold = 2;
    private const string NotificationTypeSms = "sms";
    private const string NotificationTypeEmail = "email";
    private const string NotificationTypeBoth = "both";

    public List<RepairOrder> Orders { get; set; } = new();
    public JsonFileStore<RepairOrder> Store { get; set; } = new();
    public OrderStatusHelper StatusHelper { get; set; } = new();
    public NotificationFacade Notifier { get; set; }
    public List<string> Notifications { get; set; } = new();

    private PartService PartServiceRef { get; }

    public OrderService(NotificationFacade notifier, PartService partService)
    {
        Notifier = notifier;
        PartServiceRef = partService;
    }

    public void Load() => Orders = Store.Load("orders.json");
    public void Save() => Store.Save("orders.json", Orders);

    public RepairOrder Create(Customer? customer, Car? car, string description, Mechanic? mechanic, OrderStatus status, PaymentMethod paymentMethod)
    {
        var order = new RepairOrder
        {
            OrderNumber = "RO-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"),
            Customer = customer != null ? new EntityLink<Customer>(customer) : new EntityLink<Customer>(),
            Car = car != null ? new EntityLink<Car>(car) : new EntityLink<Car>(),
            ProblemDescription = description,
            AssignedMechanic = mechanic != null ? new EntityLink<Mechanic>(mechanic) : new EntityLink<Mechanic>(),
            Status = status,
            PaymentMethod = paymentMethod,
            Cost = 0
        };
        order.AddStatusHistory($"{DateTime.Now:g}: order created with status {status}");
        Orders.Add(order);
        mechanic?.AssignOrder(order.Id);
        return order;
    }

    public void Update(RepairOrder order, Customer? customer, Car? car, string description, Mechanic? mechanic, OrderStatus status, decimal cost, PaymentMethod paymentMethod)
    {
        order.Customer = customer != null ? new EntityLink<Customer>(customer) : new EntityLink<Customer>();
        order.Car = car != null ? new EntityLink<Car>(car) : new EntityLink<Car>();
        order.ProblemDescription = description;
        order.AssignedMechanic = mechanic != null ? new EntityLink<Mechanic>(mechanic) : new EntityLink<Mechanic>();
        order.PaymentMethod = paymentMethod;
        order.Cost = cost;
        if (order.Status != status)
            ChangeStatus(order, status, NotificationType.Both);
    }

    public void ChangeStatus(RepairOrder order, OrderStatus newStatus, NotificationType notificationType)
    {
        StatusHelper.MarkStatus(order, newStatus);
        if (newStatus == OrderStatus.Ready)
            order.Cost = CalculateCost(order, true, order.PaymentMethod, PartServiceRef.Parts);
        if (!string.IsNullOrEmpty(order.AssignedMechanic.Id) && !order.AssignedMechanic.Entity!.AssignedOrderIds.Contains(order.Id))
            order.AssignedMechanic.Entity.AssignOrder(order.Id);
        NotifyAboutStatus(order, notificationType);
    }

    public void AddWork(RepairOrder order, string name, double hours, decimal cost)
    {
        var work = new RepairWork { Name = name, Hours = hours, Cost = cost };
        order.AddWork(work);
        order.Cost = CalculateCost(order, false, order.PaymentMethod, PartServiceRef.Parts);
    }

    public bool UsePart(RepairOrder order, Part part, int qty)
    {
        if (part.Stock < qty)
            return false;

        part.Stock -= qty;
        for (var i = 0; i < qty; i++)
            order.AddUsedPart(part.Id);
        order.Cost += part.Price * qty * PartMarkupRate;
        order.AddStatusHistory($"{DateTime.Now:g}: part used {part.Name} x{qty}");
        return true;
    }

    public decimal CalculateCost(RepairOrder order, bool final, PaymentMethod paymentMethod, List<Part> allParts)
    {
        var works = order.Works.Sum(x => x.Cost + (decimal)x.Hours * (order.AssignedMechanic.Entity?.HourRate ?? 0));
        var parts = order.UsedPartIds
            .Select(id => allParts.FirstOrDefault(p => p.Id == id))
            .Where(p => p != null)
            .Sum(p => p!.Price * PartsCostMultiplier);
        var result = works + parts;

        if (paymentMethod == PaymentMethod.Card)
            result += result * CardSurchargeRate;

        if (order.Customer.Entity != null && order.Customer.Entity.Cars.Count > MultiCarThreshold)
            result -= result * MultiCarDiscountRate;

        if (final && order.Status == OrderStatus.Ready)
            result += CompletionFee;

        var largeOrderDiscount = result > LargeOrderThreshold ? result * LargeOrderDiscountRate : 0m;
        return result - largeOrderDiscount;
    }

    public string BuildDetails(RepairOrder order)
    {
        var sb = new StringBuilder();
        sb.AppendLine(order.ToString());
        sb.AppendLine(order.ProblemDescription);
        sb.AppendLine("Works:");
        foreach (var work in order.Works)
            sb.AppendLine(" - " + work);
        sb.AppendLine("History:");
        foreach (var h in order.StatusHistory)
            sb.AppendLine(" - " + h);

        var firstCarOwnerPhone = GetFirstCarOwnerPhone(order);
        if (firstCarOwnerPhone != null)
            sb.AppendLine("First car owner phone: " + firstCarOwnerPhone);

        return sb.ToString();
    }

    private string? GetFirstCarOwnerPhone(RepairOrder order)
    {
        var customer = order.Customer.Entity;
        if (customer == null || customer.Cars.Count == 0)
            return null;
        return customer.Cars[0].Owner.Entity?.Phone;
    }

    public void NotifyAboutStatus(RepairOrder order, NotificationType type)
    {
        var phone = order.Customer.Entity?.Phone ?? "";
        var email = order.Customer.Entity?.Email ?? "";
        var text = $"Order {order.OrderNumber}: new status {order.Status}";
        Notifier.Notify(type, phone, email, "Order status", text);
        Notifications.Add($"{DateTime.Now:g}: {type} {text}");
    }
}