// //Number 1
// int[] intArray = new int[20];

// for (int i = 0 ; i < intArray.Length ; i++)
// {
//   intArray[i] = i * 5;
// }
// foreach (var item in intArray)
// {
//   Console.Write($"{item}, ");
// }

// //Number 2

// Console.WriteLine("length of array 1: ");
// int length = int.Parse(Console.ReadLine());

// int[] array1 = new int[length];
// Console.WriteLine("length of array 2: ");
// int length2 = int.Parse(Console.ReadLine());
// int[] array2 = new int[length2];
// Console.WriteLine("Enter elements for array 1");
// for (var i = 0; i < array1.Length; i++)
// {
//   Console.WriteLine($"Enter element at index {i} : ");
//   array1[i] = int.Parse(Console.ReadLine());
// }

// Console.WriteLine("Enter elements for array 2");
// for (var i = 0; i < array2.Length; i++)
// {
//   Console.WriteLine($"Enter element at index {i} : ");
//   array2[i] = int.Parse(Console.ReadLine());
// }

// if (array1.Length == array2.Length)
// {
//   int count = 0;
//   for (var i = 0; i < array1.Length; i++)
//   {
//     if (array1[i] == array2[i])
//       count++;
//   }

//   string result = count == array1.Length ? "The elements in the array are the same" : $" {array1.Length - count} elements are not the same";

//   Console.WriteLine(result);
// }
// else
// {
//   Console.WriteLine("The two arrays are not of the same length");
// }


// //Number 3

// char[] charArray1 = ['a', 'b', 'c', 'd'];
// char[] charArray2 = ['a', 'a', 'c', 'd'];

// if (charArray1.Length > charArray2.Length)
// {
//   Console.WriteLine("charArray1 is smaller because it has smaller length than charArray2");
// }
// else if(charArray1.Length < charArray2.Length)
// {
//   Console.WriteLine("charArray2 is smaller because it has smaller length than charArray1");
// }
// else
// {
//   for (var i = 0; i < charArray1.Length; i++)
//   {
//     if (charArray1[i] > charArray2[i])
//     {
//       Console.WriteLine("charArray2 is smaller");
//       break;
//     }
//     if(charArray1[i] < charArray2[i])
//     {
//       Console.WriteLine("charArray1 is smaller");
//       break;
//     }

//     if(charArray1.Length-1 == i)
//       Console.WriteLine("They are the same");


//   }
// }

// //Number 4

// int[] numberArray = [1,1,2,3,2,2,2,1];

// // intializing 1 to current count because of the first comparison
// int currentCount = 1;
// int previousCount = 0;
// string newArray ="";
// string longestSequence = "";
// for (int i = 0; i < numberArray.Length; i++)
// {
//   for (int j = i; j < numberArray.Length; j++)
//   {
//     if (numberArray[i] != numberArray[j])
//       break;
//     if (numberArray[i] == numberArray[j])
//     {
//       currentCount++;
//       newArray +=numberArray[j];
//     }
//   }
//   if (currentCount > previousCount)
//   {

//     longestSequence = newArray;
//     previousCount = currentCount;
//   }
//   newArray ="";
//   currentCount = 1;
// }
//  Console.WriteLine("Longest sequence: ");

// // //converting the string to an array
// int[] arraySequence = new int[longestSequence.Length];
// for (var i = 0; i < arraySequence.Length; i++)
// {
//   arraySequence[i] = longestSequence[i] - '0'; // converting char to int using  Ascii subtraction;
// }

// foreach (var item in arraySequence)
// {
//   Console.Write($"{item}, ");
// }



// // Number 5

// int[] numberArray = [1,1,2,3,2,3,4,5];

// int currentCount = 1;
// int comparisonValue ;
// string maximumInt ="";
// string temp = "";
// int previousCount = 0;

// for (int i = 0; i < numberArray.Length; i++)
// {
//   comparisonValue = numberArray[i];

//   for (var j = i; j < numberArray.Length; j++)
//   {
//     if (numberArray[j] != comparisonValue)
//       break;
//     if (numberArray[j] == comparisonValue)
//     {
//       currentCount++;
//       temp += numberArray[j];
//     }
//     comparisonValue++;
//   }
//   if(currentCount > previousCount)
//   {
//     previousCount = currentCount;
//     maximumInt = temp;
//   }
//   temp = "";
//   currentCount = 1;
// }


//  Console.WriteLine("Longest sequence: ");

// // //converting the string to an array
// int[] arraySequence = new int[maximumInt.Length];
// for (var i = 0; i < arraySequence.Length; i++)
// {
//   arraySequence[i] = maximumInt[i] - '0'; // converting char to int using  Ascii subtraction;
// }

// foreach (var item in arraySequence)
// {
//   Console.Write($"{item}, ");
// }

// //Number 6

// int[] numberArray = [1,1,2,3,2,3,4,5];

// int currentCount = 1;
// int comparisonValue ;
// string maximumInt ="";
// string temp = "";
// int previousCount = 0;

// for (int i = 0; i < numberArray.Length; i++)
// {
//   comparisonValue = numberArray[i];

//   for (var j = i; j < numberArray.Length; j++)
//   {

//     if (numberArray[j] == comparisonValue)
//     {
//       currentCount++;
//       temp += numberArray[j];
//       comparisonValue += 2;
//     }
//   }
//   if(currentCount > previousCount)
//   {
//     previousCount = currentCount;
//     maximumInt = temp;
//   }
//   temp = "";
//   currentCount = 1;
// }


//  Console.WriteLine("Longest sequence: ");

// // //converting the string to an array
// int[] arraySequence = new int[maximumInt.Length];
// for (var i = 0; i < arraySequence.Length; i++)
// {
//   arraySequence[i] = maximumInt[i] - '0'; // converting char to int using  Ascii subtraction;
// }

// foreach (var item in arraySequence)
// {
//   Console.Write($"{item}, ");
// }

// //Number 7

// Console.WriteLine("Enter number to check: ");
// int number = int.Parse(Console.ReadLine());
// int[] numberArray = [1,1,2,3,2,2,2,1];

// // intializing 1 to current count because of the first comparison
// int currentCount = 1;
// int previousCount = 0;
// string newArray ="";
// string longestSequence = "";
// for (int i = 0; i < numberArray.Length; i++)
// {
//   for (int j = i; j < numberArray.Length; j++)
//   {
//     if (number != numberArray[j])
//       break;
//     if (number == numberArray[j])
//     {
//       currentCount++;
//       newArray +=numberArray[j];
//     }
//   }
//   if (currentCount > previousCount)
//   {

//     longestSequence = newArray;
//     previousCount = currentCount;
//   }
//   newArray ="";
//   currentCount = 1;
// }

// // //converting the string to an array
// int[] arraySequence = new int[longestSequence.Length];
// for (var i = 0; i < arraySequence.Length; i++)
// {
//   arraySequence[i] = longestSequence[i] - '0'; // converting char to int using  Ascii subtraction;
// }
// int sum = 0;
// foreach (var item in arraySequence)
// {
//   sum += item;
// }

// Console.WriteLine($"Sum of the longest sequence is {sum}");


// //Number 8

// int[] myArray = {12,2,3,54,6,2,1,2,10} ;

// for (int i = 0; i < myArray.Length; i++)
// {
//   for (int j = 0; j < myArray.Length-1; j++)
//   {
//     if (myArray[j] > myArray[j+1])
//     {
//       int a = myArray[j];
//       myArray[j] = myArray[j+1];
//       myArray[j+1]= a;
//     }
//   }
// }

// foreach (var item in myArray)
// {
//   Console.Write($"{item}, ");
// }

// //Number 9




// //Number 10
// Console.WriteLine("Enter number: ");
// int num = int.Parse(Console.ReadLine());
// int count = 0;
// int[] myArray = {12,2,3,54,6,2,1,2,10} ;

// for (int i = 0; i < myArray.Length; i++)
// {
//     if (myArray[i] == num)
//     {
//       count++;
//     }
// }

// Console.WriteLine($"{num} occured {count} times");

//Number 11



// Console.WriteLine("Enter number: ");
// int num = int.Parse(Console.ReadLine());
// int[] myArray = { 12, 2, 3, 54, 6, 2, 1, 2, 10 };
// string sequence = "";
// bool found = false;
// for (int i = 0; i < myArray.Length; i++)
// {
//   int sum = 0;
//   sequence = "";
//   for (var j = i; j < myArray.Length; j++)
//   {
//     sum += myArray[j];
//     sequence += myArray[j];
//     if(sum > num)
//       break;
//     if (sum == num)
//     {
//       found = true;
//       break;
//     }
//   }
//   if (found)
//     break;

// }

// foreach (var item in sequence)
// {
//   Console.Write($"{item}, ");
// }


// Number 12 
// a


// int[,] matrix = new int[4,4];
// int count = 1;
// for (var i = 0; i < 4; i++)
// {
//   for (var j = 0; j < 4; j++)
//   {
//     matrix[j, i] = count;
//     count++;
//   }
// }

// for (var i = 0; i < matrix.GetLength(0); i++)
// {
//   for (var j = 0; j < matrix.GetLength(1); j++)
//   {
//     Console.Write(matrix[i, j] + " ");
//   }
//   Console.WriteLine();
// }
