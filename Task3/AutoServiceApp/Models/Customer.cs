namespace AutoServiceApp.Models;

public class Customer : BaseEntity, IExportable
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    [System.Text.Json.Serialization.JsonIgnore]
    public List<Car> Cars { get; set; } = new();
    public PaymentMethod LastPaymentMethod { get; set; } = PaymentMethod.Cash;

    public string Export() => $"{Name};{Phone};{Email};{Address}";
    public override string ToString() => string.IsNullOrWhiteSpace(Phone) ? Name : $"{Name} ({Phone})";
}
