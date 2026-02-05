Child child = new Child("Danjuman","Osun","Adigun","Rasaki");
//using the overloaded method
Console.WriteLine("Enter best food");
Child.BestFood(Console.ReadLine()!);

//using inherited method
Child.BestFood();

public class Father
{
  public string SurName { get; set;}
  public string StateOfOrigin { get; set;}

  public Father(string surName, string stateOfOrigin)
  {
    SurName = surName;
    StateOfOrigin = stateOfOrigin;
  }
  public virtual void Snour()
  {
    Console.WriteLine("I snour loudly");
  }
  public static  void  BestFood()
  {
      Console.WriteLine("My best food is Rice");
  }
  public static void Sleeping()
  {
    Console.WriteLine("I sleep alot");
  }
}

public class Child : Father
{
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public Child(string surName, string stateOfOrigin,string firstName, string middleName) : base(surName, stateOfOrigin)
    {
      FirstName = firstName;
      MiddleName = middleName;
    }

  public override void Snour()
  {
    Console.WriteLine("My snouring is not loud as my father");
  }
  public static void BestFood(string foodName)
  {
    Console.WriteLine($"My best food is {foodName}");
  }
  public static void Sleeping()
  {
    Console.WriteLine("I sleep late");
  }
  public void PrintDetails()
  {
    Console.WriteLine($"This are the details of this child \n Surname: {SurName} \n First Name: {FirstName} \n Last Name: {MiddleName} \n State Of Origin: {StateOfOrigin}");
  }
}



//define two classes parent class and child classs d child should inherit from d parent class inside d parent class dwe should av three different metethod over load d three method override the three methods and hise d three method