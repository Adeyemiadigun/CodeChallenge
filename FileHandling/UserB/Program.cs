// // Absolute path and relative path

// // getting absolute path  absolte path is the path from the root to the exact file location
//using file class
string absolutePath = "C:\\Users\\Adeyemi Mubarak\\Desktop\\FileHandling\\UserA\\User\\DemoA";
if (!Directory.Exists(absolutePath))
{
  Directory.CreateDirectory(absolutePath);
  Console.WriteLine("Created Successfully");
}
else
{
  Console.WriteLine("Path already exists: " + absolutePath);
}
var fPath = Path.Combine(absolutePath,"Text.txt");
if(!File.Exists(fPath))
  File.CreateText(fPath);

if (File.Exists(fPath))
{ 
  string[] lines = new string[] 
  {
    "Mubarak",
    "Adigun",
    "Wasiu",
    DateTime.Now.ToString()
  };
  // File.WriteAllLines(fPath,lines);

  File.AppendAllText(fPath,"Welcome to GFood\n");
  Console.WriteLine("Write to file successful");
}
else 
{
  Console.WriteLine("Unable to write to file");
}


// string[] myString = File.ReadAllLines(fPath);
// foreach (var item in myString)
// {
//   Console.WriteLine("{0}", item);
// }

FileInfo myFile = new FileInfo(fPath);
Console.WriteLine(myFile.FullName);
Console.WriteLine(myFile.Attributes);
Console.WriteLine(myFile.Length);


// using strem 

