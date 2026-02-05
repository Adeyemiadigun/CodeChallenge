//Question 1
// double myDouble = 45.67;
// int intConvertion = Convert.ToInt32(myDouble);
// Console.WriteLine(intConvertion);
// Question 2
// Console.WriteLine("Enter your firstname: ");
// string firstName = Console.ReadLine();
// Console.WriteLine("Enter your lastname: ");
// string lastName = Console.ReadLine();
// Console.WriteLine(firstName + " " + lastName);

// //Question3
// int age = 22;
// double weight = 68.5;
// Console.WriteLine($"I'm {age} years old and i weigh {weight}");

// //Question 4
// Console.WriteLine("Enter any Number: ");
// double userInput = Convert.ToDouble(Console.ReadLine());
// Console.WriteLine($"The square root of {userInput} is : {Math.Sqrt(userInput)}");

// //Question 5
// Console.WriteLine("Enter any string: ");
// string userString = Console.ReadLine();
// Console.WriteLine($"The first character in the string is: {userString[0]}");
// Console.WriteLine($"The last character in the string is: {userString[userString.Length - 1]}");

//Question 6
// Console.WriteLine("Enter first Number: ");
// double firstNumber = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("Enter second Number: ");
// double secondNumber = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"{firstNumber} + {secondNumber} = {firstNumber + secondNumber}");
// Console.WriteLine($"{firstNumber} - {secondNumber} = {firstNumber - secondNumber}");
// Console.WriteLine($"{firstNumber} x {secondNumber} = {firstNumber * secondNumber}");

// //Question 7
// Console.WriteLine("Enter the radius: ");
// double radius = Convert.ToDouble(Console.ReadLine());
// const double pi = 3.14159;
// double result = pi*Math.Pow(radius, 2);
// Console.WriteLine($"The area of the circle is: {result}");

// //Question 8
// Console.WriteLine("Enter the length: ");
// double length = Convert.ToDouble(Console.ReadLine());
// Console.WriteLine("Enter the Heigth: ");
// double heigth = Convert.ToDouble(Console.ReadLine());
// double perimeterOfRectangle = 2 * (length + heigth);
// Console.WriteLine($"The perimeter of the rectangle is {perimeterOfRectangle}");

//Question 9
// Console.WriteLine("Enter time in minutes: ");
// double minutes = Convert.ToInt32(Console.ReadLine());
// double hoursResult = minutes/60;
// Console.WriteLine("The minutes converted to hours is: {0:0 hour and .00 minutes}",hoursResult);
// Console.WriteLine("Enter time in hour: ");
// int hours = Convert.ToInt32(Console.ReadLine());
// int minutesResult = hours * 60;
// Console.WriteLine($"The hours converted to minutes is: {minutesResult} minutes");

// for(int i = 5; i >= 0;i--)
// {
//   for(int j = 0;j <= i; j++)
//   {
//     Console.Write("*");
//   }
//   Console.WriteLine();
// }

// Question 1
Console.WriteLine("Enter a number");
double userInput = double.Parse(Console.ReadLine());
if (userInput % 2 == 0)
{
  Console.WriteLine($"Number {userInput} is an Even Number");
}
else
{
  Console.WriteLine($"Number {userInput} is an Odd Number");
}

// Question 2
Console.WriteLine("Enter Your Score");
double score = double.Parse(Console.ReadLine());

if (score >=90 || score <=100)
{
  Console.WriteLine("You scored grade A ");
}
else if (score >=80 || score <=89)
{
  Console.WriteLine("You scored grade B ");
}
else if (score >=70 || score <=79)
{
  Console.WriteLine("You scored grade C ");
}
else if (score < 70)
{
  Console.WriteLine("You Failed!!!! ");
}
else
{
  Console.WriteLine("Your grade is not available ");
  }
//Question 3
Console.WriteLine("Enter a nmber between (1 and 7)");
int day = int.Parse(Console.ReadLine());
switch (day)
{
    case 1:
     Console.WriteLine("The day is Monday");
    break;
    case 2:
      Console.WriteLine("The day is Tuesday");
    break;
    case 3:
      Console.WriteLine("The day is Wednesday");
    break;
    case 4:
      Console.WriteLine("The day is Thursday");
    break;
    case 5:
      Console.WriteLine("The day is Friday");
    break;
    case 6:
      Console.WriteLine("The day is Saturday");
    break;
    case 7:
      Console.WriteLine("The day is Sunday");
    break;
    default:
      Console.WriteLine("Invalid Number");
    break;
}
//Question 4
Console.WriteLine("Enter Naira value");
double naira = double.Parse(Console.ReadLine());
string message = 
"""
Enter the following numbers to convert to its equivalent.
1. Naira to Dollar
2. Naira to Euro
3. Naira to Pound
""";
Console.WriteLine(message);
Console.WriteLine("Enter a number above to convert:");
int response = int.Parse(Console.ReadLine());
switch (response)
{
  case 1:
    double nairaToDollar = naira * 0.00062;
    Console.WriteLine($"The equivalent of ₦ {naira}  to Dollar is $ {nairaToDollar}");
  break;
  case 2:
    double nairaToEuro = naira * 0.00061;
    Console.WriteLine($"The equivalent of ₦ {naira}  to Euro is € {nairaToEuro} ");
  break;
  case 3:
    double nairaToPound = naira * 0.00049;
    Console.WriteLine($"The equivalent of ₦{naira}  to Pound is £ {nairaToPound}");
  break;
  default:
    Console.WriteLine("Enter the valid Numbers displayed above 👆👆👆");
  break;
}

//Question 5
Console.WriteLine("Enter any Number");
double userNumber = double.Parse(Console.ReadLine());

if (userNumber < 0)
{
  Console.WriteLine($"{userNumber} is a negative number");
}
else if (userNumber > 0)
{
  Console.WriteLine($"{userNumber} is a positive number");
}
else
{
  Console.WriteLine("The Number is Zero");
}