// See https://aka.ms/new-console-template for more information
// "Hello, World!" = 1;

/* 
default value 
primitive type and custom type 
primitive are all the types dat are embeded in the language
custom are all the types dat are defined by the user 
And they are classified into two value type and reference type


value typed stored in the stack, hold on to thier value in d stack and has fixed memory.
reference type deos not hold to its value and default value default value is null
stgring is a reference type
Heap 
*/

// int[] integerArray = new int[5];
// integerArray[0] = 21;
// integerArray[1] = 90;
// integerArray[2] = 3;
// integerArray[3] = 30;
// integerArray[4] = 5;
// Console.WriteLine(integerArray[0]);
// Console.WriteLine(integerArray[1]);
// Console.WriteLine(integerArray[2]);
// Console.WriteLine(integerArray[3]);
// Console.WriteLine(integerArray[4]);

// string[] stringArray = new string[5];
// Console.WriteLine(stringArray[0]);
// Console.WriteLine(stringArray[1]);
// Console.WriteLine(stringArray[2]);
// Console.WriteLine(stringArray[3]);
// Console.WriteLine(stringArray[4]);
// stringArray[0] = "Adigun";
// stringArray[1] = "Mubarak";
// stringArray[2] = "Adeyemi";
// stringArray[3] = "Qudus";
// stringArray[4] = "sule";
// Console.WriteLine(stringArray[0]);
// Console.WriteLine(stringArray[1]);
// Console.WriteLine(stringArray[2]);
// Console.WriteLine(stringArray[3]);
// Console.WriteLine(stringArray[4]);

// int[] integerArray = new int[5];
// for (int i = 0; i < integerArray.Length; i++)
// {
//   Console.WriteLine($"Enter element at index {i}");
//   int input = int.Parse(Console.ReadLine());
//   integerArray[i] = input;
// }
// for (int i = 0; i < integerArray.Length; i++)
// {
//   Console.WriteLine($"integerArray[{i}] = {integerArray[i]}");
// }

// foreach (var item in integerArray)
// {
//   Console.WriteLine(item); 
// }

// string[] stringArray = new string[5];
// for (int i = 0; i < stringArray.Length; i++)
// {
//   Console.WriteLine($"Enter element at index {i}");
//   stringArray[i] =  Console.ReadLine();
// }
// Console.WriteLine();

// for (int i = 0; i < stringArray.Length; i++)
// {
//   Console.WriteLine($"stringArray[{i}] = {stringArray[i]}");

// }
// Console.WriteLine();
// foreach (var item in stringArray)
// {
//   Console.WriteLine(item); 
// }

// string[] stringArray2 = {"muba", "	", "", "",};

// for (int i = 0; i < stringArray2.Length; i++)
// {
//   Console.WriteLine($"stringArray[{i}] = {stringArray2[i]}");
// }

double[] doubleNum = {1.2,2.3,4.2,45};
string[] names = {"mubarak","sodiq","ogbon","baba sala",};

for (double i = 0; i < doubleNum.Length; i++)
{
  Console.WriteLine($"doubleNum[{i}] = {doubleNum[i]}");
}
foreach (var item in doubleNum)
{
  Console.WriteLine(item); 
}

for (string i = 0; i < names.Length; i++)
{
  Console.WriteLine($"names[{i}] = {names[i]}");
}


foreach (var item in names)
{
  Console.WriteLine(item); 
}

