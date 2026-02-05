public class Rectangle : Shape
{

  public Rectangle(double length, double width)
  {
    Length = length;
    Width = width;
  }

    public override double CalculateArea()
    {
      return Length*Width;
    }

    public override double CalculatePerimeter()
  {
    return 2 * (Length + Width);
  }
}