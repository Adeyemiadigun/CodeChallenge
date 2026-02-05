//Number 1
// int[] array = SumTarget([2,7,11,15], 9);
// if (array != null)
// {
//   foreach (int item in array)
//   {
//     Console.Write($"{item}, ");
//   }
// }
// else
// {
//   Console.WriteLine("No number sum up to the target value");
// }
// static int[] SumTarget(int[] array, int target)
// {
//   for (int i = 0 ; i < array.Length ; i++)
//   {
//     if(i+1 < array.Length)
//     {
//       if(array[i] + array[i+1] == target)
//       {
//         return [i,i+1];
//       }
//     }
//   }
//   return null;
// }



//Number 2

// int k;
// int[] expectedNums = Remove([3,2,2,3],3);

// if (expectedNums is null)
// {
//   Console.WriteLine("No number equals to the target value");
// }
// else
// {
//   Console.WriteLine("Number of values equal to target : k");
//   foreach (var item in expectedNums)
//   {
//     Console.Write($"{item}, ");
//   }  
// }
// int[] Remove(int[] array,int target)
// {
//   k =  TargetCount(array, target);
//   int[] result = new int[k];
//   int j = 0;
//   for(int i = 0; i < array.Length; i++)
//   { 
//     if (k == 0)
//       return null;
//     if(array[i] != target)
//     {
//       result[j] = array[i];
//       j++;
//     }
//   }
//   return result;
// }

// static int TargetCount(int[] array, int target)
// {
//   int count = 0;
//   for (int i = 0; i < array.Length; i++)
//   {
//     if (array[i] == target)
//     {
//       count++;
//     }
//   }
//   return count;
// }
 
// Number 3

// int result = FindIndex([1,3,5,6],7);
// if (result == 0)
// {
//   Console.WriteLine("Target is way above the sequence in the array ");
// }
// else
// {
// Console.WriteLine($"Target found / will be found at index : {result}");
// }


// static int FindIndex(int[]array, int target)
// {
//   for(int i = 0; i < array.Length; i++)
//   {
//     if(array[i] == target)
//     {
//       return i;
//     }
//     if(array[i] > target)
//     {
//       return i;
//     }
//     if(array[array.Length-1] + 1 == target)
//     {
//       return array.Length;
//     }

//   }
//     return 0;
// }

      




