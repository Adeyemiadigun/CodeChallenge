public abstract class Shape
{
  public double Length { get; set; }
  public double Width { get; set; }
  public double Height { get; set; }

  public abstract double CalculatePerimeter();
  public abstract double CalculateArea();


}