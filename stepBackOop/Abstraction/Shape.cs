public abstract class IShape
{
  public double Length { get; set; }
  public double Height { get; set; }
  public double Width { get; set; } 

  public IShape(double length, double height, double width)
  {
    Length = length;
    Height = height;
    Width = width;
  }
  public abstract double CalculateArea();
}