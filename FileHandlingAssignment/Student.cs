public class Student
{
  public int Id { get;set;}
  public string FirstName { get; set; }
  public string LastName { get; set; }
  public string Email { get; set; }
  public string Password { get; set; }
  public int Age { get; set; }
 public DateOnly Date{ get; set;}

  public Student(int id, string firstName, string lastName, int age, string email, string password,DateOnly date)
  {
    Id = id;
    FirstName = firstName;
    LastName = lastName;
    Age = age;
    Email = email;
    Password = password;
    Date = date;
  }
}