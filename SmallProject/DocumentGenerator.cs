public abstract class DocumentGenerator
{
  public abstract void AddTitle();
  public abstract void AddBody();
  public virtual void Generate()
  {
    AddTitle();
    AddBody();
    Console.WriteLine("Document Generated");
  }
}