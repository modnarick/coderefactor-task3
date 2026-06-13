using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class RelinkService
{
    public void RelinkAll(List<Customer> customers, List<Car> cars, List<RepairOrder> orders, List<Mechanic> mechanics)
    {
        foreach (var c in customers)
            foreach (var car in cars.Where(x => x.Owner.Id == c.Id))
                c.AddCar(car);

        foreach (var car in cars)
            car.Owner.Entity = customers.FirstOrDefault(x => x.Id == car.Owner.Id);

        foreach (var order in orders)
        {
            order.Customer.Entity = customers.FirstOrDefault(x => x.Id == order.Customer.Id);
            order.Car.Entity = cars.FirstOrDefault(x => x.Id == order.Car.Id);
            order.AssignedMechanic.Entity = mechanics.FirstOrDefault(x => x.Id == order.AssignedMechanic.Id);
        }

        foreach (var m in mechanics)
            foreach (var order in orders.Where(x => x.AssignedMechanic.Id == m.Id))
                if (!m.AssignedOrderIds.Contains(order.Id))
                    m.AssignOrder(order.Id);
    }
}