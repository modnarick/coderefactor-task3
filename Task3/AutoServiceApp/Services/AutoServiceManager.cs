using System.Text;
using AutoServiceApp.Helpers;
using AutoServiceApp.Models;
using AutoServiceApp.Storage;

namespace AutoServiceApp.Services;

public class AutoServiceManager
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

    public List<Customer> Customers { get; set; } = new();
    public List<Car> Cars { get; set; } = new();
    public List<RepairOrder> Orders { get; set; } = new();
    public List<Part> Parts { get; set; } = new();
    public List<Mechanic> Mechanics { get; set; } = new();
    public List<string> Notifications { get; set; } = new();

    public JsonFileStore<Customer> CustomerStore { get; set; } = new();
    public JsonFileStore<Car> CarStore { get; set; } = new();
    public JsonFileStore<RepairOrder> OrderStore { get; set; } = new();
    public JsonFileStore<Part> PartStore { get; set; } = new();
    public JsonFileStore<Mechanic> MechanicStore { get; set; } = new();
    public SmsNotifier SmsNotifier { get; set; } = new();
    public EmailSender EmailSender { get; set; } = new();
    public ReportService ReportService { get; set; } = new();
    public OrderStatusHelper StatusHelper { get; set; } = new();
    public NotificationFacade Notifier { get; set; }

    public AutoServiceManager()
    {
        Notifier = new NotificationFacade(SmsNotifier, EmailSender);
    }

    public void Load()
    {
        Customers = CustomerStore.Load("customers.json");
        Cars = CarStore.Load("cars.json");
        Orders = OrderStore.Load("orders.json");
        Parts = PartStore.Load("parts.json");
        Mechanics = MechanicStore.Load("mechanics.json");
        RelinkEverything();
        if (Customers.Count == 0 && Cars.Count == 0 && Mechanics.Count == 0)
            Seed();
    }

    public void SaveAll()
    {
        CustomerStore.Save("customers.json", Customers);
        CarStore.Save("cars.json", Cars);
        OrderStore.Save("orders.json", Orders);
        PartStore.Save("parts.json", Parts);
        MechanicStore.Save("mechanics.json", Mechanics);
    }

    public void RelinkEverything()
    {
        foreach (var c in Customers)
        {
            foreach (var car in Cars.Where(x => x.Owner.Id == c.Id))
                c.AddCar(car);
        }

        foreach (var car in Cars)
            car.Owner.Entity = Customers.FirstOrDefault(x => x.Id == car.Owner.Id);

        foreach (var order in Orders)
        {
            order.Customer.Entity = Customers.FirstOrDefault(x => x.Id == order.Customer.Id);
            order.Car.Entity = Cars.FirstOrDefault(x => x.Id == order.Car.Id);
            order.AssignedMechanic.Entity = Mechanics.FirstOrDefault(x => x.Id == order.AssignedMechanic.Id);
        }

        foreach (var m in Mechanics)
        {
            foreach (var order in Orders.Where(x => x.AssignedMechanic.Id == m.Id))
                if (!m.AssignedOrderIds.Contains(order.Id))
                    m.AssignOrder(order.Id);
        }
    }

    public Customer AddCustomer(string name, string phone, string email, string address)
    {
        var c = new Customer { Name = name, Phone = phone, Email = email, Address = address };
        Customers.Add(c);
        SaveAll();
        return c;
    }

    public void UpdateCustomer(Customer customer, string name, string phone, string email, string address)
    {
        customer.Name = name;
        customer.Phone = phone;
        customer.Email = email;
        customer.Address = address;
        foreach (var order in Orders.Where(x => x.Customer.Id == customer.Id))
            order.Customer.Entity = customer;
        SaveAll();
    }

    public void DeleteCustomer(Customer customer)
    {
        Customers.Remove(customer);
        foreach (var car in Cars.Where(x => x.Owner.Id == customer.Id).ToList())
            Cars.Remove(car);
        foreach (var order in Orders.Where(x => x.Customer.Id == customer.Id).ToList())
            Orders.Remove(order);
        SaveAll();
    }

    public Car AddCar(Customer? owner, string make, string model, int year, string vin, int mileage, string licensePlate)
    {
        var car = new Car
        {
            Owner = owner != null ? new EntityLink<Customer>(owner) : new EntityLink<Customer>(),
            Make = make,
            Model = model,
            Year = year,
            Vin = vin,
            LicensePlate = licensePlate
        };
        car.UpdateMileage(mileage);
        Cars.Add(car);
        owner?.AddCar(car);
        SaveAll();
        return car;
    }

    public void UpdateCar(Car car, Customer? owner, string make, string model, int year, string vin, int mileage, string licensePlate)
    {
        car.Owner = owner != null ? new EntityLink<Customer>(owner) : new EntityLink<Customer>();
        car.Make = make;
        car.Model = model;
        car.Year = year;
        car.Vin = vin;
        car.UpdateMileage(mileage);
        car.LicensePlate = licensePlate;
        RelinkEverything();
        SaveAll();
    }

    public void DeleteCar(Car car)
    {
        Cars.Remove(car);
        foreach (var c in Customers)
        {
            var match = c.Cars.FirstOrDefault(x => x.Id == car.Id);
            if (match != null)
                c.RemoveCar(match);
        }
        foreach (var order in Orders.Where(x => x.Car.Id == car.Id).ToList())
            Orders.Remove(order);
        SaveAll();
    }

    public Mechanic AddMechanic(string name, string specialization, decimal hourRate)
    {
        var m = new Mechanic { Name = name, Specialization = specialization, HourRate = hourRate };
        Mechanics.Add(m);
        SaveAll();
        return m;
    }

    public void UpdateMechanic(Mechanic m, string name, string specialization, decimal hourRate)
    {
        m.Name = name;
        m.Specialization = specialization;
        m.HourRate = hourRate;
        SaveAll();
    }

    public void DeleteMechanic(Mechanic m)
    {
        Mechanics.Remove(m);
        foreach (var order in Orders.Where(o => o.AssignedMechanic.Id == m.Id))
            order.AssignedMechanic = new EntityLink<Mechanic>();
        SaveAll();
    }

    public Part AddPart(string name, string article, decimal price, int stock)
    {
        var p = new Part { Name = name, Article = article, Price = price, Stock = stock };
        Parts.Add(p);
        SaveAll();
        return p;
    }

    public void UpdatePart(Part part, string name, string article, decimal price, int stock)
    {
        part.Name = name;
        part.Article = article;
        part.Price = price;
        part.Stock = stock;
        SaveAll();
    }

    public void DeletePart(Part p)
    {
        Parts.Remove(p);
        SaveAll();
    }

    public RepairOrder CreateOrder(Customer? customer, Car? car, string description, Mechanic? mechanic, OrderStatus status, PaymentMethod paymentMethod)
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
        if (mechanic != null)
            mechanic.AssignOrder(order.Id);
        SaveAll();
        return order;
    }

    public void UpdateOrder(RepairOrder order, Customer? customer, Car? car, string description, Mechanic? mechanic, OrderStatus status, decimal cost, PaymentMethod paymentMethod)
    {
        order.Customer = customer != null ? new EntityLink<Customer>(customer) : new EntityLink<Customer>();
        order.Car = car != null ? new EntityLink<Car>(car) : new EntityLink<Car>();
        order.ProblemDescription = description;
        order.AssignedMechanic = mechanic != null ? new EntityLink<Mechanic>(mechanic) : new EntityLink<Mechanic>();
        order.PaymentMethod = paymentMethod;
        order.Cost = cost;
        if (order.Status != status)
            ChangeOrderStatus(order, status, NotificationTypeBoth);
        RelinkEverything();
        SaveAll();
    }

    public void ChangeOrderStatus(RepairOrder order, OrderStatus newStatus, string notificationType)
    {
        StatusHelper.MarkStatus(order, newStatus);
        if (newStatus == OrderStatus.Ready)
            order.Cost = CalculateOrderCost(order, true, order.PaymentMethod);
        if (!order.AssignedMechanic.Id.Equals("") && !order.AssignedMechanic.Entity!.AssignedOrderIds.Contains(order.Id))
            order.AssignedMechanic.Entity.AssignOrder(order.Id);
        NotifyAboutStatus(order, notificationType);
        SaveAll();
    }

    public void AddWorkToOrder(RepairOrder order, string name, double hours, decimal cost)
    {
        var work = new RepairWork { Name = name, Hours = hours, Cost = cost };
        order.AddWork(work);
        order.Cost = CalculateOrderCost(order, false, order.PaymentMethod);
        SaveAll();
    }

    public bool UsePartForOrder(RepairOrder order, Part part, int qty)
    {
        if (part.Stock < qty)
            return false;

        part.Stock -= qty;
        for (var i = 0; i < qty; i++)
            order.AddUsedPart(part.Id);
        order.Cost += part.Price * qty * PartMarkupRate;
        order.AddStatusHistory($"{DateTime.Now:g}: part used {part.Name} x{qty}");
        SaveAll();
        return true;
    }

    public decimal CalculateOrderCost(RepairOrder order, bool final, PaymentMethod paymentMethod)
    {
        var works = order.Works.Sum(x => x.Cost + (decimal)x.Hours * (order.AssignedMechanic.Entity?.HourRate ?? 0));
        var parts = order.UsedPartIds
            .Select(id => Parts.FirstOrDefault(p => p.Id == id))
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

    public string BuildOrderDetails(RepairOrder order)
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

    public string BuildReports(DateTime from, DateTime to)
    {
        var report = new RepairReport { Title = "General report", From = from, To = to, Orders = Orders };

        return ReportService.BuildRevenueReport(report.Orders, from, to) + "\n"
            + ReportService.BuildPopularWorks(report.Orders) + "\n\n"
            + ReportService.BuildMechanicsLoad(Mechanics, report.Orders) + "\n"
            + ReportService.BuildPartsStock(Parts);
    }

    public List<RepairOrder> GetOrdersForMechanic(Mechanic m)
    {
        var result = new List<RepairOrder>();
        foreach (var id in m.AssignedOrderIds)
        {
            var o = Orders.FirstOrDefault(x => x.Id == id);
            if (o != null)
                result.Add(o);
        }
        return result;
    }

    public void NotifyAboutStatus(RepairOrder order, string type)
    {
        var phone = order.Customer.Entity?.Phone ?? "";
        var email = order.Customer.Entity?.Email ?? "";
        var text = $"Order {order.OrderNumber}: new status {order.Status}";

        Notifier.Notify(type, phone, email, "Order status", text);

        Notifications.Add($"{DateTime.Now:g}: {type} {text}");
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