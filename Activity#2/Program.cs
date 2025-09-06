using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
          string product = "Desktop Computer";
          double price = 25999;
          int quantity = 2;

          double total = price * quantity;

          Console.WriteLine("Product: " + product);
          Console.WriteLine("Price: " + price);
          Console.WriteLine("Quantity: " + quantity);
          Console.WriteLine("Total: " + total);
          Console.ReadLine();
        }
    }
}
