namespace Starbacks.Lib
{
  public class Menu
  {
    public Product[] Products { get; set; } = Array.Empty<Product>();

    public void AddProduct(Product product)
    {
      var productList = Products.ToList();
      productList.Add(product);
      Products = productList.ToArray();
    }

    public void RemoveProduct(string productName)
    {
      Products = Products.Where(p => p.Name != productName).ToArray();
    }

    public void PrintMenu()
    {
      Console.WriteLine("Menu:");
      foreach (var product in Products)
      {
        Console.WriteLine($"- {product.Name}: ${product.Price:F2}");
      }
    }
  }
}