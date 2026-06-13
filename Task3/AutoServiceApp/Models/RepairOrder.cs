namespace AutoServiceApp.Models;

public class RepairOrder : BaseEntity
{
    public string OrderNumber { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string CarId { get; set; } = "";
    [System.Text.Json.Serialization.JsonIgnore]
    public Customer? Customer { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Car? Car { get; set; }
    public string ProblemDescription { get; set; } = "";
    public OrderStatus Status { get; set; } = OrderStatus.New;
    public string AssignedMechanicId { get; set; } = "";
    [System.Text.Json.Serialization.JsonIgnore]
    public Mechanic? AssignedMechanic { get; set; }
    public DateTime AcceptedAt { get; set; } = DateTime.Now;
    public DateTime? CompletedAt { get; set; }
    public decimal Cost { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    private readonly List<RepairWork> _works = new();
    private readonly List<string> _usedPartIds = new();
    private readonly List<string> _statusHistory = new();

    public IReadOnlyList<RepairWork> Works => _works;
    public IReadOnlyList<string> UsedPartIds => _usedPartIds;
    public IReadOnlyList<string> StatusHistory => _statusHistory;

    public void AddWork(RepairWork work) => _works.Add(work);
    public void RemoveWork(RepairWork work) => _works.Remove(work);
    public void AddUsedPart(string partId) => _usedPartIds.Add(partId);
    public void AddStatusHistory(string entry) => _statusHistory.Add(entry);

    public override string ToString()
    {
        var client = Customer?.Name ?? CustomerId;
        var car = Car == null ? CarId : $"{Car.Make} {Car.Model}";
        return $"{OrderNumber}: {client}, {car}, {Status}, {Cost:C}";
    }
}

public class UrgentRepairOrder : RepairOrder
{
    public const decimal DefaultUrgentFee = 500;
    public bool NeedTaxi { get; set; }
    public decimal UrgentFee { get; set; } = DefaultUrgentFee;
}

public class WarrantyRepairOrder : RepairOrder
{
    public string WarrantyNumber { get; set; } = "";
    public bool ApprovedByDealer { get; set; }
}
