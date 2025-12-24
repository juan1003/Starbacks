namespace Starbacks.Lib
{
  public class Order
  {
    public string CustomerName { get; set; } = string.Empty;
    public Product[] Items { get; set; } = Array.Empty<Product>();
    public double TotalAmount { get; set; }

    public void AddItem(Product product)
    {
      var itemList = Items.ToList();
      itemList.Add(product);
      Items = itemList.ToArray();
      TotalAmount += product.Price;
    }

    public void RemoveItem(string productName)
    {
      var itemList = Items.ToList();
      var productToRemove = itemList.FirstOrDefault(p => p.Name == productName);
      if (productToRemove != null)
      {
        itemList.Remove(productToRemove);
        Items = itemList.ToArray();
        TotalAmount -= productToRemove.Price;
      }
    }

    // calculate total amount
    public double CalculateTotal()
    {
      return Items.Sum(item => item.Price);
    }

    public void ClearOrder()
    {
      Items = Array.Empty<Product>();
      TotalAmount = 0;
    }

    // print order details
    public void PrintOrderDetails()
    {
      Console.WriteLine($"Order for {CustomerName}:");
      foreach (var item in Items)
      {
        Console.WriteLine($"- {item.Name}: ${item.Price:F2}");
      }
      Console.WriteLine($"Total Amount: ${TotalAmount:F2}");
    }
  }
}