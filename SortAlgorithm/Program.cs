// int max = FindMaxMin([5,10,90,45,77,99,120,190], out int min);

// Console.WriteLine($"Maximum Value: {max}");	

// Console.WriteLine($"Minimum Value: {min}");

// static int FindMaxMin(int[] arr, out int min)
// {
//   int max = int.MinValue;
//   min = int.MaxValue;
//   foreach (var item in arr)
//   {
//     if (item > max)
//     {
//       max = item;
//     }
//     if (item < min)
//     {
//       min = item;
//     }
//   }
//   return max;
// }

// char[] sorted = SortArray(['c','x','Z','A','b','a','i']);
// foreach (var item in sorted)
// {
//   Console.Write($"{item}, ");
// }

// static char[] SortArray(char[] array)
// {
//   for (int i = 0; i < array.Length; i++)
//   {
//     for (int j = i + 1; j < array.Length; j++)
//     {
//       if (array[i] > array[j])
//       {
//         char temp = array[i];
//         array[i] = array[j];
//         array[j] = temp;
//       }
//     }
//   }
//   return array;
// }

Person[] people = new Person[3];
Person person1 = new Person(1,"John",20,new DateTime(1998,01,1));
people[0] = person1;
Person person2 = new Person(2,"Jane",25,new DateTime(1993,12,25));
people[1] = person2;
Person person3 = new Person(3,"Bob",30,new DateTime(1988,05,15));
people[2] = person3;
// static Person[] SortPeople(Person[] people)
// {
//   for(int i = 0; i < people.Length; i++)
//   {
//     for(int j = i+1; j < people.Length; j++)
//     {
//       if(people[i].Name[0] > people[j].Name[0] )
//       {
//         Person temp = people[i];
//         people[i] = people[j];
//         people[j] = temp;
//       }
//     }
//   }

// }

//sorting// by name

int SortByName(Person p,Person y)
{
  return String.Compare(p.Name, y.Name);
}
var SortBy = BubbleSortByName(people,SortByName);
foreach (var item in SortBy)
{
  Console.WriteLine($"{item.Id} {item.Name} {item.Age} {item.Date}");
}

Person[] BubbleSortByName(Person[] array,Func<Person,Person,int>Comparer)
{
  int n = array.Length;
  for(int i = 0; i < n - 1; i++)
  {
    for(int j = 0; j < n-1-i; j++)
    {
      if(Comparer(array[j], array[j+1]) > 0)
      {
        Person temp = array[j];
        array[j] = array[j+1];
        array[j+1] = temp;
      }
    }
  }
  return array;
}


//Sorting by date

// int SortByAge(Person p, Person y)
// {
//   return p.Date.CompareTo(y.Date);
// }
// var SortBy = BubbleSortByName(people, SortByAge);
// foreach (var item in SortBy)
// {
//   Console.WriteLine($"{item.Name} {item.Age} {item.Date}");
// }
// Person[] BubbleSortByName(Person[] array, Func<Person, Person, int> Comparer)
// {

//   int n = array.Length;
//   for (int i = 0; i < n - 1; i++)
//   {
//     for (int j = 0; j < n - 1 - i; j++)
//     {
//       if (Comparer(array[j], array[j + 1]) > 0)
//       {
//         Person temp = array[j];
//         array[j] = array[j + 1];
//         array[j + 1] = temp;
//       }
//     }
//   }
//   return array;
// }


//Sorting By age
// int SortByAge(Person p, Person y)
// {
//   return p.Age.CompareTo(y.Age);
// }
// var SortBy = BubbleSortByName(people, SortByAge);
// foreach (var item in SortBy)
// {
//   Console.WriteLine($"{item.Name} {item.Age} {item.Date}");
// }
// Person[] BubbleSortByName(Person[] array, Func<Person, Person, int> Comparer)
// {

//   int n = array.Length;
//   for (int i = 0; i < n - 1; i++)
//   {
//     for (int j = 0; j < n - 1 - i; j++)
//     {
//       if (Comparer(array[j], array[j + 1]) > 0)
//       {
//         Person temp = array[j];
//         array[j] = array[j + 1];
//         array[j + 1] = temp;
//       }
//     }
//   }
//   return array;
// }


// int SortByAge(Person p, Person y)
// {
//   return p.Date.CompareTo(y.Date);
// }

// var SortBy = BubbleSortByName(people, SortByAge);
// Console.WriteLine(SortBy);
// int BubbleSortByName(Person[] array, Func<Person, Person, int> Comparer)
// {
//   int count = 0;
//   int n = array.Length;
//   for (int i = 0; i < n - 1; i++)
//   {
//     for (int j = 0; j < n - 1 - i; j++)
//     {
//       if (Comparer(array[j], array[j + 1]) > 0)
//       {
//         count++;
//         Person temp = array[j];
//         array[j] = array[j + 1];
//         array[j + 1] = temp;
//       }
//     }
//   }
//   return count;
// }


// generating random number, storing it an array and sorting it
// int[] ints = new int[5];
// Random random = new Random();

// for (int i = 0; i < ints.Length; i++)
// {
//   ints[i] = random.Next(1, 100);
// }
// var sortedArray = SortArray(ints);
// foreach (var item in sortedArray)
// {
//   Console.Write($"{item}, ");
// }
// static int[] SortArray(int[] array)
// {
//   for (int i = 0; i < array.Length; i++)
//   {
//     bool isSorted = false;
//     for (int j = i + 1; j < array.Length; j++)
//     {
//       if (array[i] > array[j])
//       {
//         int temp = array[i];
//         array[i] = array[j];
//         array[j] = temp;
//         isSorted = true;
//       }
//     }
//     if (isSorted== false)
//     {
//       break;
//     }
//   }
//   return array;
// }

//Time complexity 
// var sortedArray = SortArray([10, 23, 54, 34]);
// foreach (var item in sortedArray)
// {
//   Console.Write($"{item}, ");
// }
// static int[] SortArray(int[] array)
// {
//   for (int i = 0; i < array.Length; i++)
//   {
//     bool isSorted = false;
//     for (int j = 0; j < array.Length-1-i; j++)
//     {
//       if (array[j] > array[j+1])
//       {
//         int temp = array[j];
//         array[j] = array[j+1];
//         array[j+1] = temp;
//         isSorted = true;
//       }
//     }
//     if (isSorted == false)
//     {
//       break;
//     }
//   }
//   return array;
// }


