// product availability
public class Product: BaseClass
{
  public string Name { get; set; }
  public string ProductCode { get; set; }
  public int Id { get; set; }
  public string StockedDate { get; set; }
  public string Description { get; set; }

  public Decimal Price { get; set; }
  public int Quantity { get; set; }
  public bool IsAvailable = true;

  public Product(string name, string productCode, int id, string stockedDate, int quantity, decimal price, string description)
  {
    Name = name;
    ProductCode = productCode;;
    StockedDate = stockedDate;
    Price = price;
    Id = id;
    Quantity = quantity;
    Description = description;
  }

  public Product Update(string name, string productCode, string stockedDate, int quantity, decimal price, string description)
  {
    Name = name;
    ProductCode = productCode; 
    StockedDate = stockedDate;
    Price = price;
    Quantity = quantity;
    Description = description;
    return this;
  }
  public string ViewInfo()
  {
    return $"Name: {Name} {ProductCode}\n ID: {Id}\n Quantity: {Quantity}\n Price: {Price} \n Stock Date: {StockedDate}\n";
  }
  public string ProductQuantity()
  {
    return $"NAme: {Name} Quantity: {Quantity}";
  }

  public string UpdateQuantity(int quantity)
  {
    if (quantity > 0)
    {
      Quantity += quantity;
      return "Quantity Updated";
    }
    else
     return "Invalid quantity";
  }

  public string DeductQuantity(int quantity)
  {
    if ( quantity > 0 && Quantity - quantity < 0 && IsAvailable )
    {
      Quantity -= quantity;
      return $"{quantity} deducted";
    }
    else
      return "Unsuccessful Opereation";
  }
  public string CheckAvailability()
  {
    if (IsAvailable)
      return $"{Name} is available";
    else
      return $"{Name} is not available";
  }



}
    


