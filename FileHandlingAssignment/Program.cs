// using System.Text.Json;
// List<Student> students = new List<Student>();

// string path = @"C:\Users\Adeyemi Mubarak\Desktop\Software Development\FileHandlingAssignment\Object";

// if(!Directory.Exists(path))
//     Directory.CreateDirectory(path);
// var file = Path.Combine(path,"Obj.txt");

// if(!File.Exists(file))
//  File.Create(file);

// Student student1 = new Student(1,"Mubarak","Ädeyemi", 29,"adeyemi@gmail.com","SoftwareDeveloper",DateOnly.FromDateTime(DateTime.Now));
// students.Add(student1);
// Student student2 = new Student(2, "Mubarak", "Aremu", 29, "adeyemi@gmail.com", "SoftwareDeveloper", DateOnly.Parse("01-09-1996"));
// students.Add(student2);

// using (StreamWriter str = new StreamWriter(file,true))
// {
//   foreach (var item in students)
//   {
//   str.WriteLine(JsonSerializer.Serialize(item));
//   }
// }
    
// List<Student> student = new List<Student>();

// var pip = File.ReadAllLines(file);

// foreach (var item in pip)
// {
//   student.Add(JsonSerializer.Deserialize<Student>(item)!);
// }

// foreach (var item in student)
// {
//   Console.WriteLine($"Name: {item.FirstName} {item.LastName}, Age: {item.Age}, Email: {item.Email}, Password: {item.Password} Date: {item.Date}");
// }