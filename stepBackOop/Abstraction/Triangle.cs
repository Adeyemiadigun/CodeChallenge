public class Triangle : IShape
{
    public Triangle(double length, double height, double width) : base(length, height, width)
    {
      
    }

    public override double CalculateArea()
    {
       return 1/2 * Height * Width;
    }
}