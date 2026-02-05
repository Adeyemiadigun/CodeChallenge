// patients attended to
// check gender
// 
public class Doctor
{
  public string FirstName { get; set; }
  public string LastName { get; set; }
  public string? MiddleName { get; set; }
  public int Id { get; set; }
  public string Specialty { get; set; }
  public string Email { get; set; }
  public string Gender { get; set; }

  public Doctor(string firstName, string lastName, int id, string email, string specialty, string gender)
  {
    FirstName = firstName;
    LastName = lastName;
    Email = email;
    Specialty = specialty;
    Id = id;
    Gender = gender;
  }

  public Doctor Update(string firstName, string lastName, int id, string email, string specialty, string gender)
  {
    FirstName = firstName;
    LastName = lastName;
    Email = email;
    Specialty = specialty;
    Id = id;
    Gender = gender;

    return this;
  }
  public string ViewInfo()
  {
    return $"Name: {FirstName} {LastName}\n ID: {Id}\n Email: {Email}\nDepartment: {Specialty}\n Gender: {Gender}\n";
  }
  public string FullName()
  {
    if (MiddleName is not null)
    {
      return $"{LastName} {FirstName} {MiddleName}";
    }
    return $"{LastName} {FirstName}";

  }

}
