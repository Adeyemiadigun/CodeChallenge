// Console.WriteLine("Enter first Number");
// double firstNum = double.Parse(Console.ReadLine()!);
// Console.WriteLine("Enter second Number");
// double secondNum = double.Parse(Console.ReadLine()!);

// if (firstNum > secondNum)
// {
//   Console.WriteLine($"The largest number is {firstNum}");
// }
// else if(secondNum > firstNum )
// {
//   Console.WriteLine($"The largest number is {secondNum}");
// }
// else
// {
//   Console.WriteLine($"They are the same!!!");
// }

// double biggestNumber;
// biggestNumber = firstNum;
// if (secondNum > biggestNumber)
// {
//   biggestNumber = secondNum;
// }
// Console.WriteLine($"The largest number is : {biggestNumber}");

// if (firstNum != secondNum)
// {
//   if (firstNum > secondNum)
//   {
//     Console.WriteLine($"The largest number is : {firstNum}");
//   }
//   else
//   {
//     Console.WriteLine($"The largest number is : {secondNum}");
//   }
// }


// Console.WriteLine("Enter ticket amount");
// decimal amount = decimal.Parse(Console.ReadLine()!);
// if (amount >= 10000)
// {
//   if (amount == 10000)
//   {
//     Console.WriteLine("Regular");
//   }
//   if (amount > 10000 && amount == 20000)
//   {
//     Console.WriteLine("Vip");
//   }
//   if (amount > 20000 && amount == 30000)
//   {
//     Console.WriteLine("Vvip");
//   }
// }


// Console.WriteLine("how many number do you want to enter");
// int number = int.Parse(Console.ReadLine()!);
// int biggestNumber = 0;
// int smallestNumber = 0;
// int temp;
// for  (int i = 1; i <= number ; i++)
// {
//   if (i > 1)
//   {
//     Console.WriteLine($"Enter {i} Number");
//     int input = int.Parse(Console.ReadLine()!);
//     temp = input;
//     if(temp > smallestNumber && temp > biggestNumber) biggestNumber = temp;
//     if (smallestNumber > temp) smallestNumber = temp;
//   }
//   else
//   {
//     Console.WriteLine($"Enter {i} Number");
//     int input = int.Parse(Console.ReadLine()!);
//     smallestNumber = input;
//   }
// }
// Console.WriteLine($"The biggest Number is : {biggestNumber}");
// Console.WriteLine($"The smallest Number is : {smallestNumber} ");


      
    




Console.WriteLine("How many numbers do you want to enter");
int number = int.Parse(Console.ReadLine()!);
int smallest = int.MaxValue;
int biggest = int.MinValue;
for (int i = 0 ; i < number ; i++)
{
  Console.WriteLine($"Enter Number {i+1}: ");
  int input = int.Parse(Console.ReadLine()!);
  if (input < smallest) smallest = input;
  if (input > biggest) biggest = input;
}
Console.WriteLine($"The biggest Number is : {biggest}");
Console.WriteLine($"The smallest Number is : {smallest}");

