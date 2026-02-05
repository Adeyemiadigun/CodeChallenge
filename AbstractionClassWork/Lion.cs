public class Lion : Animal
{
  public string Name { get; set; }
  public string Sound { get; set; }
  public override void AddName(string name)
  {
    Name = name;
  }

  public override void AddSound(string sound)
  {
    Sound = sound;
  }
    public override void LivingEnvironment()
    {
       Console.WriteLine("I live in the forest");
    }
}