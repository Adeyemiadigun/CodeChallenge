// add to courses list
// remove from courses list
// check gender 
public class Lecturer
{
  public string FirstName { get; set; }
  public string LastName { get; set; }
  public string? MiddleName { get; set; }
  public int Id { get; set; }
  public Dictionary<string,string> Courses = new Dictionary<string,string>();
  public string Department { get; set; }
  public string Gender { get; set; }
  public string Email { get; set; }



  public Lecturer(string firstName, string lastName, int id, string email, string department,string gender)
  {
    FirstName = firstName;
    LastName = lastName;
    Email = email;
    Department = department;
    Id = id;
    Gender = gender;
  }

  public Lecturer Update(string firstName, string lastName, int id, string email, string department)
  {
    FirstName = firstName;
    LastName = lastName;
    Email = email;
    Department = department;
    Id = id;
    return this;
  }
  public string ViewInfo()
  {
    return $"Name: {FirstName} {LastName}\n ID: {Id}\n Email: {Email}\nDepartment: {Department} \n Gender: {Gender}";
  }
  public string FullName()
  {
    if (MiddleName is not null)
    {
      return $"{LastName} {FirstName} {MiddleName}";
    }
    return $"{LastName} {FirstName}";

  }
  public string AddCourse(string courseCode, string course)
  {
    if (!Courses.ContainsKey(courseCode))
    {
      Courses.Add(courseCode,course);
      return "Course added successfully";
    }
    else
      return "Course already exists";
  }
  public string RemoveCourse(string courseCode, string course)
  {
    if (Courses.ContainsKey(courseCode))
    {
      Courses.Remove(course);
      return "Course removed successfully";
    }
    else
      return "Course not found";
      
  }
  public void ViewCourse()
  {
    foreach (var item in Courses)
    {
      Console.WriteLine($"Course code{item.Key} Course {item.Value}");
    }
  }

}
