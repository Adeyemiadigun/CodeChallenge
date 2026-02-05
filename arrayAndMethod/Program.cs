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
// // b






// // Method



//   //No1


//    static void GreetUser()
//   {
//     Console.Write("Enter your name: ");
//     string name = Console.ReadLine();
//     Console.WriteLine($"Hello, {name}!");
//   }
// //No2
// Console.Write("Enter the first number: ");
// int num1 = int.Parse(Console.ReadLine());

// Console.Write("Enter the second number: ");
// int num2 = int.Parse(Console.ReadLine());

// int result = GetMax(num1, num2);
// if(result == 0)
//   Console.WriteLine("They are the same");
// else
//   Console.WriteLine($"The maximal number is : {result}");

// static int GetMax(int a , int b)
// {
//   if(a > b)
//     return a;
//   else if(a < b)
//     return b;
//   else
//     return 0;
// }




// // No 3
// Console.Write("Enter a number: ");
// int number = int.Parse(Console.ReadLine());
// int lastDigit = Math.Abs(number % 10);

// Console.WriteLine(GetLastDigitName(lastDigit));
// static string GetLastDigitName( int lastDigit)
// {
//   string digitName;
//   switch(lastDigit)
//   {
//     case 0 :
//       digitName = "zero";
//       break;
//     case 1 :
//       digitName = "one";
//       break;
//     case 2:
//       digitName = "two";
//       break;
//     case 3:
//       digitName = "three";
//       break;
//     case 4:
//       digitName = "four";
//       break;
//     case 5:
//       digitName = "five";
//       break;
//      case 6:
//       digitName = "six";
//       break;
//     case 7:
//       digitName = "seven";
//       break;
//     case 8:
//       digitName = "eight";
//       break;
//     case 9:
//       digitName = "nine";
//       break;
//     default:
//       digitName = "unknown";
//       break;
//     }
//    return digitName;
//   }
// // No 4
// static int CountOccurence(int[] array, int number)
// {
//   int count = 0;
//   foreach (int element in array)
//   {
//     if (element == number)
//     {
//       count++;
//     }
//   }
//   return count;
// }
// TheNumbers();

// static void TheNumbers()
// {
//   int[] numbers = { 1, 2, 3, 4, 5, 6, 3, 6, 7, 8, 9, 0, 3 };
//   int target = 3;

//   int occurrence = CountOccurence(numbers, target);
//   Console.WriteLine("The number " + target + " occurs " + occurrence + " times");
// }
// // No 5
// TheElement();
// static void TheElement()
// {
//   int[] number = { 1, 2, 3 };
//   int index0 = number[0];
//   int index2 = number[2];
//   int target = number[1];
//   IsGreater(index0, index2, target);
// }

// static void IsGreater(int index0, int index2, int target)
// {
//   if (target > index0 & target > index2)
//   {
//     Console.WriteLine("It is greater than it's neighbor");
//   }
//   else
//   {
//     Console.WriteLine("It is not greater than it's neighbor");
//   }
// }
// NO6
//       public static void FindFirstPeakElement()
// {
//   Console.WriteLine("Enter the size of the array:");
//   int size = int.Parse(Console.ReadLine());
//   if (size < 3)
//   {
//     Console.WriteLine("Not enough elements to find a peak");
//     return;
//   }
//   int[] array = new int[size];
//   Console.WriteLine("Enter the elements of the array:");
//   for (int i = 0; i < size; i++)
//   {
//     Console.Write($"Element {i + 1}: ");
//     array[i] = int.Parse(Console.ReadLine());
//   }
//   for (int i = 1; i < array.Length - 1; i++)
//   {
//     if (array[i] > array[i - 1] && array[i] > array[i + 1])
//     {
//       Console.WriteLine(i + " is the peak");
//       return;
//     }
//   }

//   // If no peak is found, print -1
//   Console.WriteLine("no peak found");
// }


// int figure = int.MinValue;
// void CompareNumber(int[] array)
// {
//   for (int i = 1; i < array.Length - 1; i++)
//     if (array[i] > array[i - 1] && array[i] > array[i + 1])
//     {
//       figure = array[i];
//       break;
//     }
// }

// void Implementation()
// {
//   Console.Write("Enter array length: ");
//   int length = Int32.Parse(Console.ReadLine()!);

//   int[] arr = new int[length];

//   for (int i = 0; i < arr.Length; i++)
//   {
//     Console.Write("Enter {0} element: ", i);
//     arr[i] = Int32.Parse(Console.ReadLine()!);
//   }

//   CompareNumber(arr);

//   if (figure == int.MinValue) Console.WriteLine("-1");
//   else Console.WriteLine("{0} is bigger than it's neighbours", figure);
// }
// Implementation();
//
// static string Reverse(string number)
// {
//   char[] charArray = number.ToCharArray();
//   Array.Reverse(charArray);
//   return new string(charArray);
// }
// UserChoice();
// static void UserChoice()
// {
//   Console.Write("Enter number: ");
//   string number = Console.ReadLine()!;

//   Console.WriteLine(Reverse(number));
// }

//No 9
// int[] array = [1, 2,25,1,34,5,7, 3, 4, 5];

// int[] newArray = SortArray(array,out int max);
// Console.WriteLine($"The max value is : {max}");

// foreach (var item in newArray)
// {
//   Console.WriteLine($"{item}, ");
// }

// static int[] SortArray(int[] array, out int maxValue)
// {
//   maxValue = int.MinValue ;
//   for (int i = 0; i < array.Length; i++)
//   {
//     if (array[i] > maxValue)
//       maxValue = array[i];
//     for (int j = 0; j < array.Length-1; j++)
//     {
//       if (array[j] > array[j+1])
//       {
//         int a = array[j];
//         array[j] = array[j+1];
//         array[j+1]= a;
//       }

//     }
//   }
//  return array;
// }

// // No 10
// Console.WriteLine("Enter number:");
// int num = int.Parse(Console.ReadLine());
// int result = Factorial(num);
// Console.WriteLine($"The factorial of {num} is : {result}");
// static int Factorial(int fact)
// {
//   int sum = 0;
//   for (var i = 1; i <= fact; i++)
//   {
//     sum += i;
//   }
//   return sum;
// }

// //No 11

//No 12
// Console.WriteLine("Enter x:");
// int x = int.Parse(Console.ReadLine());
// Console.WriteLine($"The sum of the polynomial is: {GetSumOfPoly(x)}");
// static double GetSumOfPoly(int x)
// {
//   return (3*Math.Pow(x,2)+ x -3) + (x -1);
// }
// //No 13


// Console.WriteLine("Enter x:");
// int x = int.Parse(Console.ReadLine());
// Console.WriteLine($"The product of the polynomial is: {GetSumOfPoly(x)}");
// static double GetSumOfPoly(int x)
// {
//   return (3 * Math.Pow(x, 2) + x - 3) + (x - 1);
// }