/* 
CLass is a blueprint

an instance of a class is the copy of each class u instantiate

an object/ instance of a class is the product of a class 

class constructor is a method to create an instance of a class
Solid 
S - single responsibility
o - 
*/
public class Student
{
  public string FirstName { get; set; }
  public string LastName { get; set; }
  public string? MiddleName { get; set; }
  public int Age { get; set; }
  public string MatricNo { get; set; }
  public string Email { get; set; }
  public string Department { get; set; }
  public string Faculty { get; set; }

  public Student(string firstName, string lastName, int age, string matricNo, string email, string department, string faculty)
  {
    FirstName = firstName;
    LastName = lastName;
    Age = age;
    MatricNo = matricNo;
    Email = email;
    Department = department;
    Faculty = faculty;
  }

  public string FullName()
  {
    if (MiddleName is not null)
    {
      return $"{LastName} {FirstName} {MiddleName}";
    }
    return $"{LastName} {FirstName}";

  }
  public void ViewInfo()
  {

  }
  public Student Update(string firstName, string lastName, string middleName, int age, string matricNo, string email, string department, string faculty)
  {
    FirstName = firstName;
    LastName = lastName;
    MiddleName = middleName;
    Age = age;
    MatricNo = matricNo;
    Email = email;
    Department = department;
    Faculty = faculty;
    return this;
  }

}
