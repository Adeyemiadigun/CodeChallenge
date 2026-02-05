public class Person
{
  public int Id {get; set;}
 public string Name {set;get;}
  public int Age {set;get;}
 public DateTime Date {get;set;}
  public Person(int id ,string name, int age, DateTime date)
  {
    Id = id;
    Name = name;
    Age = age;
    Date = date;
  }
}