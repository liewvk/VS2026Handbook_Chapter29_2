using System;
using System.Collections.Generic;
using System.Linq;
var inventory = new List<Product>
{
    new(1, "Keyboard", 8), new(2, "Mouse", 3), new(3, "Monitor", 2)
};
foreach (var product in inventory.Where(p => p.Stock < 5))
    Console.WriteLine($"Reorder {product.Name}: {product.Stock} left");
record Product(int Id, string Name, int Stock);

