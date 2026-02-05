public class Circle : Shape
{

  public Circle(double length )
  {
    Length = length;
  }

  public override double CalculateArea()
  {
    return 2 * Math.PI * (Math.Pow(Length, 2));
  }

  public override double CalculatePerimeter()
  {
    return 2 * Math.PI * (Math.Pow(Length, 2));
  }
}