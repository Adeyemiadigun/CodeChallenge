
// Console.Write("Enter the year: ");
// int year = int.Parse(Console.ReadLine());
// Console.Write("Enter the first day of the year (0 for Sunday, 1 for Monday, ..., 6 for Saturday): ");
// int firstDayOfYear = int.Parse(Console.ReadLine());
// int currentDayOfWeek = firstDayOfYear;


// int[] daysInMonths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

// string[] monthName = {"January","Febuary","March", "April", "May","June","July","August","September","October","November","December"};


// if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
// {
//   daysInMonths[1] = 29;
// }

// // Array of day names
// string[] dayNames = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

// for (int i = 0; i < 12; i++)
// {
//   Console.WriteLine($"{monthName[i]} 1, {year} is {dayNames[currentDayOfWeek]}");
//   currentDayOfWeek = (currentDayOfWeek + daysInMonths[i]) % 7;
// }


// Multiplication table using while loop

// Console.WriteLine("Enter the starting point");
// int startingPoint = int.Parse(Console.ReadLine());
// while (startingPoint <= 10)
// {
// int j = 1;
//   while (j <= 10 )
//   {
//     Console.Write($"{j} x {startingPoint} = {j*startingPoint}\t");
//     j++;
//   }
//   startingPoint++;
//   Console.WriteLine();
// }

// Sum of numbers from 1 to 10


// int i = 1;
// int sum = 0;
// while(i <= 10)
// {
//   sum +=i;
//   i++;
// }
// Console.WriteLine($"The sum of numbers from 1 to 10 is : {sum}");


// int i = 5;
// int factorial = 1;
// while(i >= 1)
// {
//   factorial *= i;
//   i--;
// }
// Console.WriteLine($"The factorial of 5 is {factorial}");

// double sum = 0;
// int i = 1;
// while (i <= 10)
// {
//   Console.WriteLine("Enter numbers: ");
//   sum += double.Parse(Console.ReadLine()!);
//   i++;
// }

// double average = sum/i ;
// Console.WriteLine($"The average is {average}");

// int i = 1;
// int sum = 0;
// while(i <= 5)
// {
//   sum += (i*2);
//   i++;
// }
// Console.WriteLine($"The sum of squares of numbers from 1 to 5 is : {sum}");


// int i = 1;
// int product = 1;
// while(i <= 10)
// {
//   product *=i;
//   i++;
// }
// Console.WriteLine($"The product of numbers from 1 to 10 is : {sum}");


// int[] arrayInt = [1,5,6,67,3,45];
// int max = 0;
// int i =0 ;
// while (i < arrayInt.Length) 
// {
//   if(arrayInt[i] > max)
//     max = arrayInt[i];
// }
// Console.WriteLine($"The maximum number in the array is : {max}");


// int i = 1;
// int sum = 0;
// while(i <= 20)
// {
//   if(i % 2 == 0)
//   sum += i;

//   i++;
// }
// Console.WriteLine($"The sum of even numbers from 1 to 10 is : {sum}");


// double sum = 0;
// int i = 1;
// Console.WriteLine("Enter amonut of numbers: ");
// int length = int.Parse(Console.ReadLine());
// while (i <= lenght)
// {
//   Console.WriteLine("Enter numbers: ");
//   sum += double.Parse(Console.ReadLine()!);
//   i++;
// }

// Console.WriteLine($"The Sum is {sum}");
//double sum = 0;
// int i = 1;
// Console.WriteLine("Enter amonut of numbers: ");
// int length = int.Parse(Console.ReadLine());
// do
// {
//   Console.WriteLine("Enter numbers: ");
//   sum += double.Parse(Console.ReadLine()!);
//   i++;
// }while (i <= lenght);

// Console.WriteLine($"The average is {sum}");

// int factorial = 1;
// Console.WriteLine("Enter amonut of numbers: ");
// int length = int.Parse(Console.ReadLine());
// do
// {
//   factorial *= i;
//   i--;
// }while(length >= 1);
// Console.WriteLine($"The factorial of 5 is {factorial}");

// double sum = 0;
// int i = 1;
// Console.WriteLine("Enter amonut of numbers: ");
// int length = int.Parse(Console.ReadLine());
// do
// {
//   Console.WriteLine("Enter numbers: ");
//   sum += double.Parse(Console.ReadLine()!);
//   i++;
// }while (i <= lenght);

// double average = sum/length;
// Console.WriteLine($"The average is {average}");

// int i = 1;
// int sum = 0;
// Console.WriteLine("Enter amonut of numbers: ");
// int length = int.Parse(Console.ReadLine());
// do
// {
//   sum += (i*2);
//   i++;
// }while(i <= lenght);
// Console.WriteLine($"The sum of squares of numbers from 1 to 5 is : {sum}");

// int i = 1;
// int product = 1;
// Console.WriteLine("Enter amonut of numbers: ");
// int length = int.Parse(Console.ReadLine());
// do
// {
//   product *=i;
//   i++;
// }while(i <= lenght);
// Console.WriteLine($"The product of numbers from 1 to 10 is : {sum}");

// maximum number in the array
// int[] arrayInt = [1,5,6,67,3,45];
// int max = 0;
// int i = 0 ;
// do
// {
//   if(arrayInt[i] > max)
//     max = arrayInt[i];
// }while (i < arrayInt.Length) ;
// Console.WriteLine($"The maximum number in the array is : {max}");

// int i = 1;
// int sum = 0;
// Console.WriteLine("Enter amonut of numbers: ");
// int length = int.Parse(Console.ReadLine());
// do
// {
//   if(i % 2 == 0)
//   sum += i;
//   i++;
// }while(i <= lenght);
// Console.WriteLine($"The sum of even numbers from 1 to 10 is : {sum}");

// double sum = 0;
// int i = 1;
// Console.WriteLine("Enter amonut of numbers: ");
// int length = int.Parse(Console.ReadLine());
// do
// {
//   Console.WriteLine("Enter numbers: ");
//   sum += double.Parse(Console.ReadLine()!);
//   i++;
// }while (i <= lenght);

// Console.WriteLine($"The Sum is {sum}");


// //Number 1
// Console.WriteLine("Enter First Number");
// double firstNum = double.Parse(Console.ReadLine());

// Console.WriteLine("Enter First Number");
// double secondNum = double.Parse(Console.ReadLine());
// if(firstNum > secondNum)
// {
//   double temp = firstNum + secondNum;
//   firstNum = temp - firstNum;
//   secondNum = temp - secondNum;
//   Console.WriteLine("Values swaped");

//   Console.WriteLine($"First num : {firstNum}");
//   Console.WriteLine($"Second num : {secondNum}");
// }


// Number 2

// Console.WriteLine("Enter first Number");
// int firstNumber =int.Parse(Console.ReadLine());

// Console.WriteLine("Enter second Number");
// int secondNumber = int.Parse(Console.ReadLine());

// Console.WriteLine("Enter third Number");
// int thirdNumber = int.Parse(Console.ReadLine());

// int negativeCount = 0 ;

// if (firstNumber < 0)
//   negativeCount++;
// if (secondNumber < 0)
//   negativeCount++;
// if (thirdNumber < 0)
//    negativeCount++;
// if(negativeCount == 2 || negativeCount == 0)
// {
//   Console.WriteLine("+");
// }
// else
// {
//   Console.WriteLine("-");
// }

// Number 3
// Console.WriteLine("Enter first Number");
// int firstNumber =int.Parse(Console.ReadLine());

// Console.WriteLine("Enter second Number");
// int secondNumber = int.Parse(Console.ReadLine());

// Console.WriteLine("Enter third Number");
// int thirdNumber = int.Parse(Console.ReadLine());

// if (firstNumber > secondNumber && firstNumber > thirdNumber)
// {
//   Console.WriteLine($"{firstNumber} is the greatest");
// }
// else if(secondNumber  > firstNumber  && secondNumber > thirdNumber)
// {
//   Console.WriteLine($"{secondNumber} is the greatest");
// }
// else if (thirdNumber > firstNumber && thirdNumber >  secondNumber)
// {
//   Console.WriteLine($"{thirdNumber} is the greatest");
// }
// else
// {
//   Console.WriteLine("They are the same");
// }

//Number 4

// Console.WriteLine("Enter first Number");
// int firstNumber =int.Parse(Console.ReadLine()!);

// Console.WriteLine("Enter second Number");
// int secondNumber = int.Parse(Console.ReadLine()!);

// Console.WriteLine("Enter third Number");
// int thirdNumber = int.Parse(Console.ReadLine()!);

// if (secondNumber < firstNumber)
// {
//   int temp = secondNumber;
//   secondNumber = firstNumber;
//   firstNumber = temp;
// }
// if (thirdNumber < firstNumber)
// {
//   int temp = thirdNumber;
//   thirdNumber = firstNumber;
//   firstNumber = temp;
// }
// if (secondNumber > thirdNumber)
// {
//   int temp = secondNumber;
//   secondNumber = thirdNumber;
//   thirdNumber = temp;
// }
// Console.WriteLine("--------");
// Console.WriteLine(firstNumber);
// Console.WriteLine(secondNumber);
// Console.WriteLine(thirdNumber);


//Number 5

// Console.WriteLine("Enter a number between (0-9)");
// int number = int.Parse(Console.ReadLine());
// switch (number)
// {
//   case 0:
//     Console.WriteLine("Zero");
//     break;
//   case 1:
//     Console.WriteLine("One");
//     break;
//   case 2:
//     Console.WriteLine("Two");
//     break;
//   case 3:
//     Console.WriteLine("Three");
//     break;
//   case 4:
//     Console.WriteLine("Four");
//     break;
//   case 5:
//     Console.WriteLine("Five");
//     break;
//   case 6:
//     Console.WriteLine("Six");
//     break;
//   case 7:
//     Console.WriteLine("SSeven");
//     break;
//   case 8:
//     Console.WriteLine("Eight");
//     break;
//   case 9:
//     Console.WriteLine("Nine");
//     break;
//   default:
//     Console.WriteLine($"wrong input");
//     break;
// }

//Number  6

// Console.WriteLine("Enter first Number");
// double a =int.Parse(Console.ReadLine()!);

// Console.WriteLine("Enter second Number");
// double b = int.Parse(Console.ReadLine()!);

// Console.WriteLine("Enter third Number");
// double c = int.Parse(Console.ReadLine()!);

// double discriminant = Math.Pow(b,2) - (4*(a*c));

// if (discriminant > 0)
// {
//   double quad = (- b + Math.Sqrt(discriminant))/2*a;
//   Console.WriteLine($"The equation real root is : {quad}");
// }
// else if(discriminant == 0)
// {
//   double quad = -b / (2*b);
//   Console.WriteLine($"The equation real root is : {quad}");
// }
// else
// {
//   Console.WriteLine("The equation has no real root");
// }

//Number 7

// Console.WriteLine("Enter first Number");
// int firstNum = int.Parse(Console.ReadLine());

// Console.WriteLine("Enter first Number");
// int secondNum = int.Parse(Console.ReadLine());

// Console.WriteLine("Enter first Number");
// int thirdNum = int.Parse(Console.ReadLine());

// Console.WriteLine("Enter first Number");
// int fourthNum = int.Parse(Console.ReadLine());

// Console.WriteLine("Enter first Number");
// int fifthNum = int.Parse(Console.ReadLine());


// int maxNum = int .MinValue;

// if(firstNum > maxNum)
//   maxNum = firstNum;

// if(secondNum > maxNum)
//   maxNum = secondNum;

// if(thirdNum > maxNum)
//   maxNum = thirdNum;

// if(fourthNum > maxNum)
//   maxNum = fourthNum;

// if(fifthNum > maxNum)
//   maxNum = fifthNum;


// Console.WriteLine($"The biggest Number is {maxNum}");

//Number 8

// Console.WriteLine("Enter the following to specify the type of your input \n 0 for int and double \n 1 for string");
// int userInput = int.Parse(Console.ReadLine());
// switch (userInput)
// {
//   case 0:
//     Console.WriteLine("Enter your value");
//     double input = double.Parse(Console.ReadLine());
//     Console.WriteLine(input++);
//     break;
//   case 1:
//     Console.WriteLine("Enter your value");
//     string inp = Console.ReadLine();
//     Console.WriteLine(inp+"*");

//     break;
//   default:
//     Console.WriteLine($"wrong input");
//     break;
// }

//Number 10

// Console.WriteLine("Enter a number between (1-9)");
// int number = int.Parse(Console.ReadLine());
// switch (number)
// {
//   case 1:
//   case 2:
//   case 3:
//     Console.WriteLine($"Your point is {number*10}");
//     break;
//   case 4:
//   case 5:
//   case 6:
//     Console.WriteLine($"Your point is {number * 100}");
//     break;
//   case 7:
//   case 8:
//   case 9:
//     Console.WriteLine($"Your point is {number * 1000}");
//     break;
//   default:
//     Console.WriteLine($"wrong input");
//     break;
// }

