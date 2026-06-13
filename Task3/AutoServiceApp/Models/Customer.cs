namespace AutoServiceApp.Models;

public class Customer : BaseEntity, IExportable
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";

    [System.Text.Json.Serialization.JsonIgnore]
    private readonly List<Car> _cars = new();

    [System.Text.Json.Serialization.JsonIgnore]
    public IReadOnlyList<Car> Cars => _cars;

    public void AddCar(Car car) => _cars.Add(car);
    public void RemoveCar(Car car) => _cars.Remove(car);

    public PaymentMethod LastPaymentMethod { get; set; } = PaymentMethod.Cash;

    public string Export() => $"{Name};{Phone};{Email};{Address}";
    public override string ToString() => string.IsNullOrWhiteSpace(Phone) ? Name : $"{Name} ({Phone})";
}
