using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoServiceApp.Models;
using AutoServiceApp.Storage;

namespace AutoServiceApp.Services;

public class MechanicService
{
    public List<Mechanic> Mechanics { get; set; } = new();
    public JsonFileStore<Mechanic> Store { get; set; } = new();

    public void Load() => Mechanics = Store.Load("mechanics.json");
    public void Save() => Store.Save("mechanics.json", Mechanics);

    public Mechanic Add(string name, string specialization, decimal hourRate)
    {
        var m = new Mechanic { Name = name, Specialization = specialization, HourRate = hourRate };
        Mechanics.Add(m);
        return m;
    }

    public void Update(Mechanic m, string name, string specialization, decimal hourRate)
    {
        m.Name = name;
        m.Specialization = specialization;
        m.HourRate = hourRate;
    }

    public void Delete(Mechanic m, List<RepairOrder> orders)
    {
        Mechanics.Remove(m);
        foreach (var order in orders.Where(o => o.AssignedMechanic.Id == m.Id))
            order.AssignedMechanic = new EntityLink<Mechanic>();
    }

    public List<RepairOrder> GetOrdersFor(Mechanic m, List<RepairOrder> orders)
    {
        var result = new List<RepairOrder>();
        foreach (var id in m.AssignedOrderIds)
        {
            var o = orders.FirstOrDefault(x => x.Id == id);
            if (o != null)
                result.Add(o);
        }
        return result;
    }
}