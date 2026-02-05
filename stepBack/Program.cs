// prompt ur user to take in two numbers if the two numbers are nto the same swap their values if they are the same check if the addition of the two number  are even

// Console.WriteLine("Enter first number");
// int firstNumber = int.Parse(Console.ReadLine());
// Console.WriteLine("Enter second number");
// int secondNumber = int.Parse(Console.ReadLine());
// if( firstNumber == secondNumber)
// {
//   int sum = firstNumber + secondNumber;
//   if( sum % 2 == 0)
//   {
//     Console.WriteLine($"The sum of the {firstNumber} and {secondNumber} is an even number");
//   }
//   else
//   {
//     Console.WriteLine($"The sum of the {firstNumber} and {secondNumber} is not an even number");

//   }
// }
// else
// {
//   // int c = a + b;
//   // a = c - a;
//   // b = c - b;

//   int temp = firstNumber + secondNumber;
//   firstNumber = temp - firstNumber;
//   secondNumber = temp - secondNumber;
//   Console.WriteLine($"Values swaped");
//   // int temp = firstNumber;
//   // firstNumber = secondNumber;
//   // secondNumber = temp;
//   Console.WriteLine($"first number: {firstNumber}");
//   Console.WriteLine($"second number: {secondNumber}");
// }
// 365



// 30 days in sep april june and november

// Console.WriteLine("Enter the year");
// int year = int.Parse(Console.ReadLine());
// Console.WriteLine("Enter 1 for monday \n 2 for Tuesday \n 3 for wednesday \n 4 for Thursday \n 5 for Friday \n 6 for Satyrday \n 7 for sunday");
// int day = int.Parse(Console.ReadLine());



// if (day == 1)
// {

// }
// else if(day == 2)
// {
//   Console.WriteLine($"january 1, {year} is Tuesday");
// }
// else if(day == 3)
// {
//   Console.WriteLine($"january 1, {year} is Wednesday");
// }
// else if (day == 4)
// {
//   Console.WriteLine($"january 1, {year} is Thursday");
// }
// else if (day == 5)
// {
//   Console.WriteLine($"january 1, {year} is Friday");
// }
// else if (day == 6)
// {
//   Console.WriteLine($"january 1, {year} is Saturday");
// }
// else if (day == 7)
// {
//   Console.WriteLine($"january 1, {year} is Sunday");
// }
// else
// {
//   Console.WriteLine("Wrong option");
// }
// + - + = -, --+ + , 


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

// Console.WriteLine("Enter Number");
// int number = int.Parse(Console.ReadLine());

//  if(number > 0)
//  {
//   Console.WriteLine("positive");
// }
// else
// {
//   Console.WriteLine("negative");
// }


// Console.WriteLine("Enter first Number");
// int firstNumber =int.Parse(Console.ReadLine());

// Console.WriteLine("Enter second Number");
// int secondNumber = int.Parse(Console.ReadLine());

// if (firstNumber > secondNumber)
// {
//   Console.WriteLine($"{firstNumber} is the greatest");
// }
// else if(firstNumber < secondNumber)
// {
//   Console.WriteLine($"{secondNumber} is the greatest");
// }
// else
// {
//   Console.WriteLine("They are the same");
// }

// Console.WriteLine("Enter an alphabet");
// char alphabet = char.ToLower(char.Parse(Console.ReadLine()));

// if (alphabet == 'a'|| alphabet ==  'e' || alphabet == 'i' || alphabet == 'o' || alphabet == 'u')
// {
//   Console.WriteLine($"{alphabet} is a vowel");
// }
// else
// {
//   Console.WriteLine($"{alphabet} is a consonant");
// }


// using System.IO.Pipes;

// Console.WriteLine("Enter score");
// double score = double.Parse(Console.ReadLine());

// if (score > 70)
// {
//   Console.WriteLine("A");
// }
// else if(score > 60)
// {
//   Console.WriteLine("B");
// }
// else if (score > 50)
// {
//   Console.WriteLine("c");
// }
// else if (score > 40)
// {
//   Console.WriteLine("D");
// }
// else if (score > 35)
// {
//   Console.WriteLine("E");
// }
// else
// {
//   Console.WriteLine("F");
// }

// Console.WriteLine("Enter year");
// int year = int.Parse(Console.ReadLine());

// if( year % 400 == 0 || year % 4 == 0 )
// {
//   Console.WriteLine($"{year} is a leap year");
// }
// else
// {
//   Console.WriteLine($"{year} is not a leap year");
// }



Console.WriteLine("Enter an alpabet");
char alphabet = char.ToLower(char.Parse(Console.ReadLine()));
switch(alphabet)
{
  case 'a':
  case 'e':
  case 'i':
  case 'o':
  case 'u':
    Console.WriteLine($"{alphabet} is a vowel");
    break;
  case 'b':
  case 'c':
  case 'd':
  case 'f':
  case 'g':
  case 'h':
  case 'j':
  case 'k':
  case 'l':
  case 'm':
  case 'n':
  case 'p':
  case 'q':
  case 'r':
  case 's':
  case 't':
  case 'v':
  case 'w':
  case 'x':
  case 'y':
  case 'z':
    Console.WriteLine($"{alphabet} is a consonant");
    break;
  default:
    Console.WriteLine($"wrong input");
    break;
}
