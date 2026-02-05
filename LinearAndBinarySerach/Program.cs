//O(1)Consotant time runs once
// O(n) linear time runs the number of times of input i will run to the end
//O log(n) slashing of the input or looping

// algirhm 
// cases - best cases - aveage case - worst case scenario

// searching for id 
using System.Security.AccessControl;

Console.WriteLine("enter target");
int target = int.Parse(Console.ReadLine());
int[] input = [0, 5, 7, 8, 10];

Console.WriteLine($"{BinarySearch(input,target)}");
static int BinarySearch(int[] input, int target)
{
  int high = input.Length-1;
  int low = 0;
  while(low <= high)
  {
    int mid = (low + high) / 2;
    int guess = input[mid];
    if(guess < target)
    {
      low = mid + 1;
    }
    if(guess > target)
    {
      high = mid - 1;
    }
    if(guess == target)
    {
      return mid;
    }
  }
  return -1;
}

// 1234567


