public class Triangle : Shape
{

  public Triangle(double length, double width, double heigth)
  {
    Length = length;
    Height = heigth;
    Width = width;
  }

  public override double CalculateArea()
  {
    return 1 / 2 * Height * Width;
  }

  public override double CalculatePerimeter()
  {
    return Length+Height+Width;
  }
}