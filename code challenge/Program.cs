// Number 1
int[] nums =[1,1];
double result = SumSquares(nums);
Console.WriteLine($"The sum of the squares of the distinct counts in all subarrays is: {result}");

static double SumSquares(int[] nums)
{
  double sum = 0;
  double prod = 1;
  for (int i = 0; i < nums.Length; i++)
  {
    sum += Math.Pow(nums[i], 2);
    prod *= nums[i];
  }
  return sum+Math.Pow(prod, 2);
}

//Number 2
// int[] arr = [3,0,1,1,9,7];
// int a = 7;
// int b = 2;
// int c = 3;
// int count = GoodTripletCount(arr,a,b,c);
// Console.WriteLine($"The number of good triplets is: {count}");
// static int GoodTripletCount(int[] arr, int a, int b, int c)
// {
//   int count = 0;
//   for (int i = 0; i < arr.Length; i++)
//   {
//     for (int j = i + 1; j < arr.Length; j++)
//     {
//       for (int k = j + 1; k < arr.Length; k++)
//       {
//         if (Math.Abs(arr[i] - arr[j]) <= a && Math.Abs(arr[j] - arr[k]) <= b && Math.Abs(arr[i] - arr[k]) <= c)
//         {
//            count++;
//         }
//       }
//     }
//   }
//   return count;
// }


