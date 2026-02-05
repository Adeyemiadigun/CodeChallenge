// //must have a base case and recursive case
// //recursion 


// static int AddCount(int a , int b)
// {
//   int add = a;
//   if (a <= b)
//   {
//     a++;
//   add = add + AddCount(a,b);
  
//   }
//   return add;
// }

// Console.WriteLine(AddCount(3,10));

// write a fuction that print a countdown 3,2,1 be sure to collect the start point from the user
//Which print out how many number is divible by 2 evenly

// static int CountDown(int a)
// {
//   int count = a;
//   if(a > 0)
//   {
//       Console.Write($"{a},");
//       a--;
//      count = CountDown(a);
//   }
//   return 0;
// }
// Console.WriteLine("Enter starting point");
// int startingPoint = int.Parse(Console.ReadLine());
// // Console.WriteLine("Enter Ending point");
// // int endingPoint = int.Parse(Console.ReadLine());
// Console.Write(CountDown(startingPoint));



// static int divisibleCount(int a)
// {
//   int count = 0;
//   if (a > 0 && a % 2 == 0)
//   {
//     count++;
//     a /= 2;
//    count += divisibleCount(a) ;
    
//   }
//   return count;
    
// }
// Console.WriteLine(divisibleCount(4));

static int GetDivisibilityCount(int number)
{
  int count = 0;
  if ( number > 0 && number % 2 == 0)
  {
    count ++;
    number = number/2;
    count += GetDivisibilityCount(number);
  }
  return count;
}
Console.WriteLine(GetDivisibilityCount(8));