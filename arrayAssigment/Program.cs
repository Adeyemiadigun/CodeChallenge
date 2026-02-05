// Console.WriteLine("Enter the lenght of the array: ")
// int[] array = new int[int.Parse(Console.ReadLine())];
// for (int i =0 ; i< array.Length; i++)
// {
//   Console.Write($"\nEnter value at index {i}: ");
//   array[i] = int.Parse(Console.ReadLine());
// }
// for (int i =0 ; i< array.Length; i++)
// {
//   Console.Write(array[i]);
// }
  

// Console.WriteLine("Enter the lenght of the array: ")
// int[] array = new int[int.Parse(Console.ReadLine())];
// for (int i =0 ; i< array.Length; i++)
// {
//   Console.Write($"\nEnter value at index {i}: ");
//   array[i] = int.Parse(Console.ReadLine());
// }
// Console.WriteLine("The values of the aray are")
// for (int i =0 ; i< array.Length; i++)
// {
//   Console.Write(array[i]);
// }

// for (int i = array.Length ; i >= 0; i++)
// {
//   Console.Write(array[i]);
// }
  
// int sum =0;
// Console.WriteLine("Enter the lenght of the array: ")
// int[] array = new int[int.Parse(Console.ReadLine())];
// for (int i =0 ; i< array.Length; i++)
// {
//   Console.Write($"\nEnter value at index {i}: ");
//   array[i] = int.Parse(Console.ReadLine());
//   sum += array[i];
// }
// Console.WriteLine($"The sum is {sum}: ");

// Console.WriteLine("Enter the lenght of the array: ")
// int[] array = new int[int.Parse(Console.ReadLine())];
// int[] secondArray = new int[array.Length];
// for (int i =0 ; i< array.Length; i++)
// {
//   Console.Write($"\nEnter value at index {i}: ");
//   array[i] = int.Parse(Console.ReadLine());
//   secondArray[i] = array[i];
// }
// Console.WriteLine("The values of the first array are :")
// for (int i =0 ; i< array.Length; i++)
// {
//   Console.Write(array[i]);
// }

// Console.WriteLine("The values of the second array are :")
// for (int i =0 ; i< secondArray.Length; i++)
// {
//   Console.Write(secondArray[i]);
// }


Console.WriteLine("Enter the lenght of the array: ");
int[] array = new int[int.Parse(Console.ReadLine())];
for (int i =0 ; i< array.Length; i++)
{
  Console.Write($"\nEnter value at index {i}: ");
  array[i] = int.Parse(Console.ReadLine());
}
int duplicateCount = 0;
int[] duplicateNumbers = new int[array.Length];

for (int i = 0 ; i < array.Length ; i++ )
{
  if (duplicateNumbers.Contains(array[i])) continue;
  for (int j = i+1 ; j < array.Length ; j++)
  {
    if (array[i] == array[j]) 
    {
      duplicateCount++;
      duplicateNumbers[i] = array[i];
      break;
    }
  }
}

Console.WriteLine($"\nThe duplicate count is : {duplicateCount}");

