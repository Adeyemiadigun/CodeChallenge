public abstract class Animal
{
  public abstract void AddName(string name);
  public abstract void AddSound(string soundName);
  public virtual void LivingEnvironment()
  {
    Console.WriteLine("I Live inside water");
  }
  public void Kingdom()
  {
    Console.WriteLine("I belong to the animal kingdom");
  }
}