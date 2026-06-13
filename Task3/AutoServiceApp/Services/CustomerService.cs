using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoServiceApp.Models;
using AutoServiceApp.Storage;

namespace AutoServiceApp.Services;

public class CustomerService
{
    public List<Customer> Customers { get; set; } = new();
    public JsonFileStore<Customer> Store { get; set; } = new();

    public void Load() => Customers = Store.Load("customers.json");
    public void Save() => Store.Save("customers.json", Customers);

    public Customer Add(string name, string phone, string email, string address)
    {
        var c = new Customer { Name = name, Phone = phone, Email = email, Address = address };
        Customers.Add(c);
        return c;
    }

    public void Update(Customer customer, string name, string phone, string email, string address)
    {
        customer.Name = name;
        customer.Phone = phone;
        customer.Email = email;
        customer.Address = address;
    }

    public void Delete(Customer customer) => Customers.Remove(customer);
}