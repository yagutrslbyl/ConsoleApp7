using ConsoleApp7;
using System.ComponentModel;
Manager<Product> productManager = new Manager<Product>();

Product p1 = new Product { Id = 1, Name = "Glass", Price = 20 };
Product p2 = new Product { Id = 2, Name = "Weapon", Price = 200 };
Product p3 = new Product { Id = 3, Name = "Crown", Price = 208 };
productManager.Add(p3);
productManager.Add(p2);
productManager.Add(p1);
foreach (var p in productManager.GetAll())
{
    Console.WriteLine("Product name: "+ p.Name);
}
productManager.Update(p3);
foreach (var p in productManager.GetAll())
{
    Console.WriteLine("Product name: " + p.Name);
}