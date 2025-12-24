using System.Runtime.CompilerServices;
using Starbacks.Lib;

namespace Starbacks
{
  public class Program
  {
    private static string MainMenu = @"
    Welcome to Starbacks!
    1. View Menu
    2. Place Order
    3. Exit
    ";
    public static int Main()
    {
      Console.WriteLine(MainMenu);

      // Program loop
      var running = true;

      while (running)
      {
        Console.Write("Select option: ");
        var choice = Console.ReadLine();

        switch (choice)
        {
          case "1":
            var menu = new Menu();
            menu.AddProduct(new Product { Name = "Espresso", Price = 2.50 });
            menu.AddProduct(new Product { Name = "Cappuccino", Price = 3.00 });
            menu.AddProduct(new Product { Name = "Latte", Price = 3.50 });
            menu.PrintMenu();
            break;
          case "2":
            var orderLoop = true;
            var order = new Order();
            Console.Write("Enter customer name: ");
            order.CustomerName = Console.ReadLine() ?? "Guest";
            while (orderLoop)
            {
              Console.Write("Enter product name to add to order (or 'done' to finish): ");
              var productName = Console.ReadLine();
              if (productName?.ToLower() == "done")
              {
                orderLoop = false;
                continue;
              }

              // For simplicity, we create a dummy product with a fixed price
              var product = new Product { Name = productName ?? "Unknown", Price = 2.00 };
              order.AddItem(product);
              Console.WriteLine($"{product.Name} added to order.");
            }
            order.PrintOrderDetails();
            break;
          case "3":
            running = false;
            Console.WriteLine("Goodbye!");
            break;
          default:
            Console.WriteLine("Invalid option, please try again.");
            break;
        }

        if (running)
        {
          Console.WriteLine(MainMenu);
        }
      }

      return 0;
    }
  }
}