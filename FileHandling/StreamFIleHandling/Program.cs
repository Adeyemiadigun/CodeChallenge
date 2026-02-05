string path = Directory.GetCurrentDirectory();
var newPath = Path.Combine( path, "Context");
Directory.CreateDirectory(newPath);
var newp = Path.Combine(newPath,"Text.txt");
if (!File.Exists(newp))
  using (File.Create(newp));

// using (var str = new StreamWriter(newp, true))
// {
//   // str.WriteLine("Welcome to the GFood App ");
//   for (int i = 1; i <= 10; i++)
//   {
//     str.WriteLine("welcome : " + i);
//   }
// };

using (var streamReader = new StreamReader(newp))
{
  var read = true;
  while (read)
  {
    var line = streamReader.ReadLine();
    if(string.IsNullOrEmpty(line))
      read = false;
    Console.WriteLine(line);
  }
  // or the ReadToEnd method
  // Console.WriteLine(streamReader.ReadToEnd());
}


