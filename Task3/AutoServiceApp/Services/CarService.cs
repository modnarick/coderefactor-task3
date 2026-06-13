using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoServiceApp.Models;
using AutoServiceApp.Storage;

namespace AutoServiceApp.Services;

public class CarService
{
    public List<Car> Cars { get; set; } = new();
    public JsonFileStore<Car> Store { get; set; } = new();

    public void Load() => Cars = Store.Load("cars.json");
    public void Save() => Store.Save("cars.json", Cars);

    public Car Add(Customer? owner, string make, string model, int year, string vin, int mileage, string licensePlate)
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
        return car;
    }

    public void Update(Car car, Customer? owner, string make, string model, int year, string vin, int mileage, string licensePlate)
    {
        car.Owner = owner != null ? new EntityLink<Customer>(owner) : new EntityLink<Customer>();
        car.Make = make;
        car.Model = model;
        car.Year = year;
        car.Vin = vin;
        car.UpdateMileage(mileage);
        car.LicensePlate = licensePlate;
    }

    public void Delete(Car car, List<Customer> customers, List<RepairOrder> orders)
    {
        Cars.Remove(car);
        foreach (var c in customers)
        {
            var match = c.Cars.FirstOrDefault(x => x.Id == car.Id);
            if (match != null)
                c.RemoveCar(match);
        }
        foreach (var order in orders.Where(x => x.Car.Id == car.Id).ToList())
            orders.Remove(order);
    }
}