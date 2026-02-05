public class Circle : IShape
{
  public Circle(double length, double height, double width) : base(length, height, width)
  {

  }

  public override double CalculateArea()
  {
    return 2 * Math.PI * (Math.Pow(Length, 2));
  }
}