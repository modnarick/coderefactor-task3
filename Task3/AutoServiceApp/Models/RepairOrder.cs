namespace AutoServiceApp.Models;

public class RepairOrder : BaseEntity
{
    public EntityLink<Customer> Customer { get; set; } = new();
    public EntityLink<Car> Car { get; set; } = new();
    public EntityLink<Mechanic> AssignedMechanic { get; set; } = new();

    public string OrderNumber { get; set; } = "";
    public string ProblemDescription { get; set; } = "";
    public DateTime AcceptedAt { get; set; } = DateTime.Now;
    public DateTime? CompletedAt { get; set; }
    public decimal Cost { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.New;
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
        var client = Customer.Entity?.Name ?? Customer.Id;
        var car = Car.Entity == null ? Car.Id : $"{Car.Entity.Make} {Car.Entity.Model}";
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
