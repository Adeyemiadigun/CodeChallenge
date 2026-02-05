//Number 1
// List<int> integerList = new List<int>();
// int sum = 0;
// Console.WriteLine("Enter an empty space or nothing to stop input");
// while(true)
// {
// Console.WriteLine("Enter integer values: ");
// string userInput = Console.ReadLine();
// if(string.IsNullOrEmpty(userInput)) break;
// integerList.Add(int.Parse(userInput));
// }
// foreach (var item in integerList)
// {
//   sum += item;
// }

// Console.WriteLine($"The Sum of the sequence is {sum}");
// Console.WriteLine($"The Average of the sequence is {sum/integerList.Count}");

using System.Collections;

//Number 2
// Stack<int> myStack = new Stack<int>();
// Console.WriteLine("Enter the amount of number: ");
// int length = int.Parse(Console.ReadLine());
// for(int i = 1 ; i <= length ; i++)
// {
//   Console.WriteLine("Enter integer value: ");
//   myStack.Push(int.Parse(Console.ReadLine()));
//   Console.Write($"");

// }
//   Console.WriteLine("-------------------------");

// foreach (var item in myStack)
// {
//   Console.Write($"{item}, ");
// }
//   Console.WriteLine("-------------------------");
//   Stack<int> newStack = new Stack<int>();
// foreach(var item in myStack)
// {
//   newStack.Push(item);
// }

// Console.WriteLine("Printing the values in reverse order");
// foreach (var item in newStack)
// {
//   Console.Write($"{item}, ");
// }

//Number 3
// List<int> myList = new List<int>();
// Console.WriteLine("Enter an empty space or nothing to stop input");
// while(true)
// {
//   Console.WriteLine("Enter value: ");
//   string userInput = Console.ReadLine();
//   if(string.IsNullOrEmpty(userInput)|| userInput.Equals(" "))
//     break;
//   myList.Add(int.Parse(userInput));
// }
// foreach (var item in myList)
// {
//   Console.Write($"{item}, ");
// }
// Console.WriteLine();

// // MY BUBBLE SORT IDEA

// // int temp = 0;
// // for (int i = 0; i < myList.Count ;i++ )
// // {
// // for (int j = i+1; j < myList.Count ;j++ )
// // {
// //   if (myList[j] < myList[i] )
// //   {
// //     temp = myList[i];
// //     myList[i] = myList[j];
// //     myList[j] = temp ;
// //   }
// // }
// // }
// myList.Sort();
// foreach (var item in myList)
// {
//   Console.Write($"{item}, ");
// }
// Number 4
// List<int> longestSequence = LongestSequence([2,1,2,2,3,3,1,1,2,2,2,2,5,5,5]);
// foreach (var item in longestSequence)
// {
//   Console.Write($"{item} ,");
// }

// static List<int> LongestSequence(List<int> myList)
// {
//   int currentCount = 1;
//   int previousCount = 0;
//   List<int> newList = new List<int>();
//   List<int> longestSequence = new List<int>();
//    for (int i = 0 ; i < myList.Count ; i++)
//    {
//       for (int j = i ; j < myList.Count; j++)
//       {
//         if (myList[i] != myList[j])
//            break;
//         if(myList[i] == myList[j])
//         {
//           currentCount++;
//           newList.Add(myList[j]);
//         }
//       }
//       if (currentCount > previousCount)
//       {
//         longestSequence = new List<int>(newList);
//         previousCount = currentCount;
//       }
//       newList.Clear();
//       currentCount = 1;
//    }
//   return longestSequence;
// }
        



// Number 5
// List<int> secondList = NegativeRemover([2,43,-45,56,-89]);
// foreach (var item in secondList)
// {
//   Console.Write($"{item}, ");
// }
// static List<int> NegativeRemover(List<int> myList)
// {
//   List<int> newList = new List<int>();
//    for (int i = 0 ; i < myList.Count ; i++)
//    {
//     if (myList[i] < 0)
//        continue;
//      newList.Add(myList[i]);
//    }

//   return newList;
// }
// Number 6
// List<int> myList = new List<int>();
// Console.WriteLine("Enter Lenght: ");
// int length = int.Parse(Console.ReadLine());

// for (int i = 0; i < length; i++)
// {
//   Console.WriteLine("Enter values: ");
//   myList.Add(int.Parse(Console.ReadLine()));
//}
// List<int> newList = new List<int>();
// for (int i = 0; i < myList.Count ;i++ )
// {
//   int count = 0;
//   for (int j = 0; j < myList.Count ;j++ )
//   {
//     if (myList[i] == myList[j])
//       count++;
//   }
//   if(count % 2 ==0)
//     newList.Add(myList[i]);
// }
//  foreach (var item in newList)
// {
//    Console.WriteLine($"{item}, ");
// }

//Number 7
// List<int> myList = new List<int>();
// Hashtable myHashTable = new Hashtable();

// Console.WriteLine("Enter Lenght: ");
// int length = int.Parse(Console.ReadLine());

// for (int i = 0; i < length; i++)
// {
//   Console.WriteLine("Enter values: ");
//   myList.Add(int.Parse(Console.ReadLine()));
// }

// for (int i = 0; i < myList.Count ;i++ )
// {
//   int count = 0;
//   for (int j = 0; j < myList.Count ;j++ )
//   {
//     if (myList[i] == myList[j])
//       count++;
//   }
//   if (!myHashTable.ContainsKey(myList[i]))
//        myHashTable.Add(myList[i],count);
// }
// Console.WriteLine($"Displaying number of times The numbers appear");

//  foreach (DictionaryEntry item in myHashTable)
// {
//    Console.WriteLine($"{item.Key} : {item.Value} times");
// }


// Number 8

// List<int> myList = new List<int>();
// int majorant = 0 ;
// int result = 0;
// List<int> countedNumbers = new List<int>();
// Console.WriteLine("Enter Lenght: ");
// int length = int.Parse(Console.ReadLine());

// for (int i = 0; i < length; i++)
// {
//   Console.WriteLine("Enter values: ");
//   myList.Add(int.Parse(Console.ReadLine()));
// }

// for (int i = 0; i < myList.Count ;i++ )
// {
//   int count = 0;
//   for (int j = 0; j < myList.Count ;j++ )
//   {
//     if(myList[i]==myList[j])
//       count++;
//   }
//   if(!countedNumbers.Contains(myList[i]))
//   {
//     if(count > (myList.Count/2))
//     {
//       result = myList[i];
//       Console.WriteLine($"{result} is the majorant");
//       break;
//     }
//   }
//   countedNumbers.Add(myList[i]);
// }

// if (result==0)
//   Console.WriteLine("majorant does not exist");

// Number 9

// Queue<int> integerQueue = new Queue<int>();
// Console.WriteLine("Enter starting point: ");
// int startingPoint = int.Parse(Console.ReadLine());
// integerQueue.Enqueue(startingPoint);
// Console.Clear();
// int s1 = startingPoint;
// for (int i =1 ; i <= 13; i++)
// {
//   if (i == 1)
//    integerQueue.Enqueue(s1 + 1);
   
//   if (i > 1)
//    integerQueue.Enqueue(s1 += 1);

//    integerQueue.Enqueue(2*s1 + 1);
//    integerQueue.Enqueue(s1+2);

// }

// foreach (var item in integerQueue)
// {
//   Console.Write($"{item}, ");
// }




// //Number 10

// Queue<int> integerQueue = new Queue<int>();
// Console.WriteLine("Enter starting point: ");
// int startingPoint = int.Parse(Console.ReadLine());
// Console.WriteLine("Enter ending point: ");
// int endingPoint = int.Parse(Console.ReadLine());
// int count = 0;
// integerQueue.Enqueue(startingPoint);
// Console.Clear();
// while(startingPoint != endingPoint)
// {
//   count++;
//   if(count > 3)
//     count = 1;
//   if(count == 1)
//   integerQueue.Enqueue(startingPoint += 1);
//   if(count == 2)
//    integerQueue.Enqueue(startingPoint += 2);
//   if (count == 3)
//    integerQueue.Enqueue(startingPoint *= 2);
// }
// foreach (var item in integerQueue)
// {
//   Console.Write($"{item}, ");
// }
  
