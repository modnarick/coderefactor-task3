using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoServiceApp.Models;
using AutoServiceApp.Storage;

namespace AutoServiceApp.Services;

public class PartService
{
    public List<Part> Parts { get; set; } = new();
    public JsonFileStore<Part> Store { get; set; } = new();

    public void Load() => Parts = Store.Load("parts.json");
    public void Save() => Store.Save("parts.json", Parts);

    public Part Add(string name, string article, decimal price, int stock)
    {
        var p = new Part { Name = name, Article = article, Price = price, Stock = stock };
        Parts.Add(p);
        return p;
    }

    public void Update(Part part, string name, string article, decimal price, int stock)
    {
        part.Name = name;
        part.Article = article;
        part.Price = price;
        part.Stock = stock;
    }

    public void Delete(Part p) => Parts.Remove(p);
}