// Question from fundamental textbook

// Number 1
// Console.WriteLine("Enter ending point");
// int endingPoint = int.Parse(Console.ReadLine());
// for (var i = 1; i <= endingPoint; i++)
// {
//   Console.WriteLine(i);
// }

//Number 2

// Console.WriteLine("Enter ending point");
// int endPoint = int.Parse(Console.ReadLine());
// for (var i = 1; i <= endPoint; i++)
// {
//   if(i % 3 ==0 && i % 7 ==0)
//   {
//     Console.WriteLine(i);
//   }
// }

//Number 3
// int max = int.MinValue;
// int min = int.MaxValue;

// for (int i = 1 ; i <= 5; i++)
// {
//   Console.WriteLine($"Enter {i} number: ");
//   int userInput = int.Parse(Console.ReadLine());
//   if( userInput > max)
//     max = userInput;
//   if (userInput < min)
//     min = userInput;
// }
// Console.WriteLine($"Biggest Number: {max}");
// Console.WriteLine($"Smallest Number: {min}");

//Number 4

// for(int i = 1 ; i <= 4; i++)
// {
//   Console.WriteLine($"Deck {i}\t");
//   for (int j =1 ; j <=13; j++)
//   {  
//     switch (i)
//     {
//       case 1:
//         if((j-1)%4==0)
//         {   
//           if(j==1)
//             Console.WriteLine($"Ace of Heart");
//           else if(j==13)
//             Console.WriteLine($"King of Heart");
//           else
//             Console.WriteLine($"{j} of Heart");
//         }
//         if ((j-2)%4==0)
//         {
//           Console.WriteLine($"{j} of Diamond");
//         }
//         if ((j-3)%4==0)
//         {
//           if (j == 11)
//             Console.WriteLine($"Jack of Spade");
//           else
//             Console.WriteLine($"{j} of Spade");
//         }
//         if ((j-4)%4==0)
//         {
//           if (j == 12)
//             Console.WriteLine($"Queen of Club");
//           else
//             Console.WriteLine($"{j} of Club");
//         }
//         break;

//       case 2:
//         if ((j - 1) % 4 == 0)
//         {
//           if (j == 1)
//             Console.WriteLine($"Ace of Diamond");
//           else if (j == 13)
//             Console.WriteLine($"King of Diamond");
//           else
//             Console.WriteLine($"{j} of Diamond");
//         }
//         if ((j - 2) % 4 == 0)
//         {
//           Console.WriteLine($"{j} of Spade");
//         }
//         if ((j - 3) % 4 == 0)
//         {
//           if (j == 11)
//             Console.WriteLine($"Jack of Club");
//           else
//             Console.WriteLine($"{j} of Club");
//         }
//         if ((j - 4) % 4 == 0)
//         {
//           if (j == 12)
//             Console.WriteLine($"Queen of Heart");
//           else
//             Console.WriteLine($"{j} of Heart");
//         }
//         break;
//       case 3:
//         if ((j - 1) % 4 == 0)
//         {
//           if (j == 1)
//             Console.WriteLine($"Ace of Spade");
//           else if (j == 13)
//             Console.WriteLine($"King of Spade");
//           else
//             Console.WriteLine($"{j} of Spade");
//         }
//         if ((j - 2) % 4 == 0)
//         {
//           Console.WriteLine($"{j} of Club");
//         }
//         if ((j - 3) % 4 == 0)
//         {
//           if (j == 11)
//             Console.WriteLine($"Jack of Heart");
//           else
//             Console.WriteLine($"{j} of Heart");
//         }
//         if ((j - 4) % 4 == 0)
//         {
//           if (j == 12)
//             Console.WriteLine($"Queen of Diamond");
//           else
//             Console.WriteLine($"{j} of Diamond");
//         }
//         break;
//       case 4:
//         if ((j - 1) % 4 == 0)
//         {
//           if (j == 1)
//             Console.WriteLine($"Ace of Club");
//           else if (j == 13)
//             Console.WriteLine($"King of Club");
//           else
//             Console.WriteLine($"{j} of Club");
//         }
//         if ((j - 2) % 4 == 0)
//         {
//           Console.WriteLine($"{j} of Heart");
//         }

//         if ((j - 3) % 4 == 0)
//         {
//           if (j == 11)
//             Console.WriteLine($"Jack of Diamond");
//           else
//             Console.WriteLine($"{j} of Diamond");
//         }
//         if ((j - 4) % 4 == 0)
//         {
//           if (j == 12)
//             Console.WriteLine($"Queen of Spade");
//           else
//             Console.WriteLine($"{j} of Spade");
//         }
//         break;
//       default:
//         Console.WriteLine();
//         break;
//     }
//   }

//   Console.WriteLine();
// }

//Number 5
// Console.WriteLine("Enter End Point");
// int endPoint = int.Parse(Console.ReadLine()!);
// Console.WriteLine("Enter number of sequence to sum:");
// int sequenceSum = int.Parse(Console.ReadLine()!);

// int previous = 0;
// int current = 1;
// //Assigning 1 to sum because the sum first two value of the sequence is 1
// int sum = 1;

// Console.WriteLine();
// //printing 0 and 1 because the sequence starts with 0,1
// Console.Write($"{previous},{current},");
// for (int i = 1; i <= endPoint ;i++)
// {
//   int sequence = current + previous;
//   previous = current;
//   current = sequence;
//   Console.Write($"{current}, ");
//   if(i <= sequenceSum)
//     sum += current;
// }
// Console.WriteLine($"\nSum of the first {sequenceSum} is : {sum}");


// Number 6

// Console.WriteLine("Enter first factorial");
// int nFactorial = int.Parse(Console.ReadLine()!);
// Console.WriteLine("Enter second factorial");
// int kFactorial = int.Parse(Console.ReadLine()!);
// for(int i = nFactorial; i >=1; i--)
// {
//   nFactorial *= i;
// }
// for (int i = kFactorial; i >= 1; i--)
// {
//   kFactorial *= i;
// }
// double result = nFactorial / kFactorial;
// Console.WriteLine($"The result is {result}");

//Number 7

// Console.WriteLine("Enter first factorial");
// int nFactorial = int.Parse(Console.ReadLine()!);
// Console.WriteLine("Enter second factorial");
// int kFactorial = int.Parse(Console.ReadLine()!);
// for(int i = nFactorial; i >=1; i--)
// {
//   nFactorial *= i;
// }
// for (int i = kFactorial; i >= 1; i--)
// {
//   kFactorial *= i;
// }
// double result = (nFactorial * kFactorial)/nFactorial-kFactorial;
// Console.WriteLine($"The result is {result}");


//Number 8
// Console.WriteLine("Enter number");
// int input = int.Parse(Console.ReadLine());
// int factorial1 = 1;
// int factorial2 = 1;
// int factorial3 = 1;
// for (int i = input; i >=1; i--)
// {
//   factorial1 *= i;
// }

// for (int i = 2*input; i >= 1; i--)
// {
//   factorial2 *= i;
// }

// for (int i = input + 1; i >= 1; i--)
// {
//   factorial3 *= i;
// }

// double result = factorial2 / (factorial1 * factorial3) ;

// Console.WriteLine($"the nth catalan number is : {result}");

// Number 9

// Console.WriteLine("Enter number");
// double firstNum = double.Parse(Console.ReadLine());

// Console.WriteLine("Enter number");
// double secondNum = double.Parse(Console.ReadLine());
// double sum = 0;
// for (double i = firstNum; i >= 1; i--)
// {
//    sum += firstNum / Math.Pow(secondNum,firstNum) ;
// }
// Console.WriteLine("The answer is : "+sum);


//Number 10

// Console.WriteLine("Enter number");
// int num = int.Parse(Console.ReadLine()!);
// if(num > 0)
// {
// for (int i = 1; i <= num; i++)
// {
//   for (int j = i; j <= i + num -1; j++)
//   {
//     Console.Write(j +" ");
//   }
//   Console.WriteLine();
// }
// }
// else
// {
//   Console.WriteLine("Invalid input");
// }

// // Number 11
// Console.WriteLine("Enter number");
// int num = int.Parse(Console.ReadLine()!);
// int sum = 0;
// int j = 1;
// for (int i = 1; i < num; i++)
// {
//   j *= 5;
//   sum += num / j ;
// }
// Console.WriteLine(sum);
// // for the confirmation of number of zeros behind the factorial of num N
// int factorial =1;
// for (int i = num; i >= 1; i--)
// {
//   factorial *= i ;
// }
// Console.WriteLine(factorial);


// Number 12

// Console.WriteLine("Enter number");
// int userInput = int.Parse(Console.ReadLine());
// bool cont = true;
// string binaryValue = "";
// while (cont)
// {
//   int bin = userInput;
//   binaryValue += Convert.ToString( bin % 2);
//   userInput /= 2;
//   if (userInput==0)
//     cont = false;
// }
// // reversing the binary
// string binaryReversed ="";
// for(int i = binaryValue.Length-1; i >=0 ; i--)
// {
//   binaryReversed += binaryValue[i];
// }
// Console.WriteLine(binaryReversed);


//Number 13
// int decimalValue = 0;
// Console.WriteLine("Enter binary input");
// string binaryInput = Console.ReadLine()!;
// for (int i = 0; i < binaryInput.Length; i++ )
// {
//   int bit = binaryInput[binaryInput.Length-1-i] - '0';
//   decimalValue += bit * (int)Math.Pow(2,i);
// }

// Console.WriteLine($"Decimal value : {decimalValue}");

// Number 14

// Console.WriteLine("Enter decimal value");
// int decimalValue = int.Parse(Console.ReadLine());
// string hexValue = "";
// while (decimalValue > 0)
// {
//   int remainder = decimalValue % 16;
//   switch (remainder)
//   {
//     case 10:
//       hexValue += 'A';
//       break;
//     case 11:
//       hexValue += 'B';
//       break;
//     case 12:
//       hexValue += 'C';
//       break;
//     case 13:
//       hexValue += 'E';
//       break;
//     case 14:
//       hexValue += 'F';
//       break;

//     default:
//       hexValue += remainder;
//       break;
//   }
//   decimalValue /= 16;
// }

// Console.WriteLine($"The hexadecimal value is : {hexValue}");


// Number 15

// int decimalValue = 0;
// Console.WriteLine("Enter binary input");
// string hexValue = Console.ReadLine()!;
// for (int i = 0; i < hexValue.Length; i++ )
// {
//   int bit;
//   switch (hexValue[i])
//   {
//     case 'A':
//       bit = 10;
//       break;
//     case 'B':
//       bit = 11;
//       break;
//     case 'C':
//       bit = 12;
//       break;
//     case 'D':
//       bit = 13;
//       break;
//     case 'E':
//       bit = 14;
//       break;
//     case 'F':
//       bit = 15;
//       break;
//     default:
//       bit = hexValue[hexValue.Length - 1 - i] - '0';
//       break;
//   }

//   decimalValue += bit * (int)Math.Pow(16,i);
// }

// Console.WriteLine($"Decimal value : {decimalValue}");

// Number 16

// Number 17

Console.WriteLine("Enter number");
int firstValue = int.Parse(Console.ReadLine());
Console.WriteLine("Enter number");
int secondValue = int.Parse(Console.ReadLine());
int numerator ;
int denomenator ;
if( firstValue > secondValue)
{

   numerator = firstValue;
   denomenator = secondValue;
}
else
{
   numerator = secondValue;
   denomenator = firstValue;
}
bool cont = true;
int remainder ;

while (cont)
{
   remainder = numerator % denomenator;
   numerator = denomenator;
   denomenator = remainder;
   if(remainder == 0 )
    cont = false;

}
Console.WriteLine($"The GCD is : {numerator}");

//LCM(a,b) = a*b /GCD

double LCM = (firstValue* secondValue)/numerator;

Console.WriteLine($"The LCM is {LCM}");


// Number 18






// for (var i = 1; i <= 4; i++)
// {
//     for (int j = 0 ; j < i; j++)
//     {
//       Console.Write("*");
//     }
//   Console.WriteLine();
// }


// int lenght = 5;

// for (int i = 1 ; i <= 10 ; i +=2)
// {
//   for (int j = 1; j <= lenght ; j++)
//   {
//     Console.Write(" ");
//   }
//   for (int k = 1 ; k <= i; k++)
//   {
//     Console.Write("*");
//   }
//   Console.WriteLine();
//   lenght--;
// }


// for (int i = 1 ; i <= 5 ; i++)
// {
//   for (int j = 1; j <= 5 ; j++)
//   {
//     if (j == i || j == ( 5 -i+1))
//     {    
//         Console.Write("*");
//     }
//     else
//     {
//       Console.Write(" ");
//     }
//   }
//   Console.WriteLine();
// }