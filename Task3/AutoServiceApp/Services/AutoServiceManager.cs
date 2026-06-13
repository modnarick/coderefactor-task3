using System.Text;
using AutoServiceApp.Helpers;
using AutoServiceApp.Models;
using AutoServiceApp.Storage;

namespace AutoServiceApp.Services;

public class AutoServiceManager
{
    public CustomerService CustomerService { get; } = new();
    public CarService CarService { get; } = new();
    public MechanicService MechanicService { get; } = new();
    public PartService PartService { get; } = new();
    public OrderService OrderService { get; }
    public ReportService ReportService { get; } = new();
    public RelinkService RelinkService { get; } = new();
    public SmsNotifier SmsNotifier { get; set; } = new();
    public EmailSender EmailSender { get; set; } = new();
    public NotificationFacade Notifier { get; set; }

    public List<Customer> Customers => CustomerService.Customers;
    public List<Car> Cars => CarService.Cars;
    public List<RepairOrder> Orders => OrderService.Orders;
    public List<Part> Parts => PartService.Parts;
    public List<Mechanic> Mechanics => MechanicService.Mechanics;
    public List<string> Notifications => OrderService.Notifications;

    public AutoServiceManager()
    {
        Notifier = new NotificationFacade(SmsNotifier, EmailSender);
        OrderService = new OrderService(Notifier, PartService);
    }

    public void Load()
    {
        CustomerService.Load();
        CarService.Load();
        OrderService.Load();
        PartService.Load();
        MechanicService.Load();
        RelinkService.RelinkAll(Customers, Cars, Orders, Mechanics);
        if (Customers.Count == 0 && Cars.Count == 0 && Mechanics.Count == 0)
            Seed();
    }

    public void SaveAll()
    {
        CustomerService.Save();
        CarService.Save();
        OrderService.Save();
        PartService.Save();
        MechanicService.Save();
    }

    public void RelinkEverything() => RelinkService.RelinkAll(Customers, Cars, Orders, Mechanics);

    public Customer AddCustomer(string name, string phone, string email, string address)
    {
        var c = CustomerService.Add(name, phone, email, address);
        SaveAll();
        return c;
    }

    public void UpdateCustomer(Customer customer, string name, string phone, string email, string address)
    {
        CustomerService.Update(customer, name, phone, email, address);
        foreach (var order in Orders.Where(x => x.Customer.Id == customer.Id))
            order.Customer.Entity = customer;
        SaveAll();
    }

    public void DeleteCustomer(Customer customer)
    {
        CustomerService.Delete(customer);
        foreach (var car in Cars.Where(x => x.Owner.Id == customer.Id).ToList())
            Cars.Remove(car);
        foreach (var order in Orders.Where(x => x.Customer.Id == customer.Id).ToList())
            Orders.Remove(order);
        SaveAll();
    }

    public Car AddCar(Customer? owner, string make, string model, int year, string vin, int mileage, string licensePlate)
    {
        var car = CarService.Add(owner, make, model, year, vin, mileage, licensePlate);
        SaveAll();
        return car;
    }

    public void UpdateCar(Car car, Customer? owner, string make, string model, int year, string vin, int mileage, string licensePlate)
    {
        CarService.Update(car, owner, make, model, year, vin, mileage, licensePlate);
        RelinkEverything();
        SaveAll();
    }

    public void DeleteCar(Car car)
    {
        CarService.Delete(car, Customers, Orders);
        SaveAll();
    }

    public Mechanic AddMechanic(string name, string specialization, decimal hourRate)
    {
        var m = MechanicService.Add(name, specialization, hourRate);
        SaveAll();
        return m;
    }

    public void UpdateMechanic(Mechanic m, string name, string specialization, decimal hourRate)
    {
        MechanicService.Update(m, name, specialization, hourRate);
        SaveAll();
    }

    public void DeleteMechanic(Mechanic m)
    {
        MechanicService.Delete(m, Orders);
        SaveAll();
    }

    public List<RepairOrder> GetOrdersForMechanic(Mechanic m) => MechanicService.GetOrdersFor(m, Orders);

    public Part AddPart(string name, string article, decimal price, int stock)
    {
        var p = PartService.Add(name, article, price, stock);
        SaveAll();
        return p;
    }

    public void UpdatePart(Part part, string name, string article, decimal price, int stock)
    {
        PartService.Update(part, name, article, price, stock);
        SaveAll();
    }

    public void DeletePart(Part p)
    {
        PartService.Delete(p);
        SaveAll();
    }

    public RepairOrder CreateOrder(Customer? customer, Car? car, string description, Mechanic? mechanic, OrderStatus status, PaymentMethod paymentMethod)
    {
        var order = OrderService.Create(customer, car, description, mechanic, status, paymentMethod);
        SaveAll();
        return order;
    }

    public void UpdateOrder(RepairOrder order, Customer? customer, Car? car, string description, Mechanic? mechanic, OrderStatus status, decimal cost, PaymentMethod paymentMethod)
    {
        OrderService.Update(order, customer, car, description, mechanic, status, cost, paymentMethod);
        RelinkEverything();
        SaveAll();
    }

    public void ChangeOrderStatus(RepairOrder order, OrderStatus newStatus, NotificationType notificationType)
    {
        OrderService.ChangeStatus(order, newStatus, notificationType);
        SaveAll();
    }

    public void AddWorkToOrder(RepairOrder order, string name, double hours, decimal cost)
    {
        OrderService.AddWork(order, name, hours, cost);
        SaveAll();
    }

    public bool UsePartForOrder(RepairOrder order, Part part, int qty)
    {
        var success = OrderService.UsePart(order, part, qty);
        if (success) SaveAll();
        return success;
    }

    public decimal CalculateOrderCost(RepairOrder order, bool final, PaymentMethod paymentMethod)
        => OrderService.CalculateCost(order, final, paymentMethod, Parts);

    public string BuildOrderDetails(RepairOrder order) => OrderService.BuildDetails(order);
    public void NotifyAboutStatus(RepairOrder order, NotificationType type) => OrderService.NotifyAboutStatus(order, type);

    public string BuildReports(DateTime from, DateTime to)
    {
        var orders = Orders;
        return ReportService.BuildRevenueReport(orders, from, to) + "\n"
            + ReportService.BuildPopularWorks(orders) + "\n\n"
            + ReportService.BuildMechanicsLoad(Mechanics, orders) + "\n"
            + ReportService.BuildPartsStock(Parts);
    }

    private void Seed()
    {
        var c1 = AddCustomer("John Parker", "+1 555 100-20-30", "john@example.com", "12 Market Street");
        var c2 = AddCustomer("Anna Stone", "+1 555 555-44-33", "anna@example.com", "45 Lake Avenue");
        var car1 = AddCar(c1, "Toyota", "Camry", 2018, "JTNB11HK303000001", 87000, "ABC123");
        AddCar(c2, "Kia", "Rio", 2021, "Z94CB41ABMR000002", 43000, "MOR777");
        var m1 = AddMechanic("Sam Miller", "engine", 1200);
        AddMechanic("Owen Lane", "electrical", 1500);
        AddPart("Oil filter", "OF-100", 650, 12);
        AddPart("Brake pads", "BR-500", 3200, 5);
        var order = CreateOrder(c1, car1, "Knock on startup, diagnostics required", m1, OrderStatus.Diagnostics, PaymentMethod.Card);
        AddWorkToOrder(order, "Computer diagnostics", 1.5, 2500);
        SaveAll();
    }
}