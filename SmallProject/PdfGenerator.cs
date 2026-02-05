public class PdfGenerator : DocumentGenerator
{
  public string Title { get; set; }
  public string Body { get; set; }

  public override void AddBody( )
  {

  }

  public override void AddTitle()
  {
   
  }
  public override void Generate()
  {
    AddTitle();
    AddBody();
    Console.WriteLine("generated pdf Document");
  }

}