namespace AutoServiceApp.Models;

public class Mechanic : BaseEntity
{
    public string Name { get; set; } = "";
    public string Specialization { get; set; } = "";
    public decimal HourRate { get; set; }

    private readonly List<string> _assignedOrderIds = new();
    public IReadOnlyList<string> AssignedOrderIds => _assignedOrderIds;

    public void AssignOrder(string orderId) => _assignedOrderIds.Add(orderId);
    public void UnassignOrder(string orderId) => _assignedOrderIds.Remove(orderId);

    public override string ToString() => $"{Name} - {Specialization}, {HourRate:C}/h";
}
