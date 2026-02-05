// add medical records
// hide medical records
// check gender
public class Patient
{
  public string FirstName { get; set; }
  public string LastName { get; set; }
  public string? MiddleName { get; set; }
  public int Id { get; set; }
  public string Gender { get; set; }
  public string Email { get; set; }

  public Patient(string firstName, string lastName, int id, string email, string gender)
  {
    FirstName = firstName;
    LastName = lastName;
    Email = email;
    Gender = gender;
    Id = id;
  }

  public Patient Update(string firstName, string lastName, int id, string email, string gender)
  {
    FirstName = firstName;
    LastName = lastName;
    Email = email;
    Gender = gender;
    Id = id;
    return this;
  }
  public string ViewInfo()
  {
    return $"Name: {FirstName} {LastName}\n ID: {Id}\n Email: {Email}\nGender: {Gender}";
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
