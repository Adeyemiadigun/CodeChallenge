// Console.WriteLine("Enter first number");
// double firstNum = double.Parse(Console.ReadLine());
// Console.WriteLine("Enter second number");
// double secondNum = double.Parse(Console.ReadLine());
// Console.WriteLine("Enter third number");
// double thirdNum = double.Parse(Console.ReadLine())
// if (firstNum > secondNum && firstNum > thirdNum)
// {
//   Console.WriteLine($"{firstNum} is the greatest");
// }
// else if(secondNum > thirdNum && secondNum > firstNum)
// {
//   Console.WriteLine($"{secondNum} is the greatest");
// }
// else
// {
//   Console.WriteLine($"{thirdNum} is the greatest");
// }
// // Question 2
// Console.WriteLine("This program checks if a character is a vowel");
// Console.WriteLine("Enter any letter");
// char userChar = char.Parse(Console.ReadLine());
// switch (char.ToLower(userChar))
// {
//   case 'a':
//   case 'e':	
//   case 'i':
//   case 'o':
//   case 'u':
//   Console.WriteLine($"{userChar} is a vowel");
//     break;
//   default:
//   Console.WriteLine($"{userChar} is not a vowel");
//     break;
// }
// // Question 3
// Console.WriteLine("Enter your age");
// int userAge = int.Parse(Console.ReadLine()); 

// if (userAge >= 18)
// {
//   Console.WriteLine("You are eligible for loan");
//   Console.WriteLine("Enter your income");
//   double income = double.Parse(Console.ReadLine());
//   string outcome = income >= 50000 ? "Loan Approved" : "Loan Denied";
//   Console.WriteLine($"Hello!, your request has been processed \n{outcome}");
// }
// else 
// {
//   Console.WriteLine("You are not eligible for loan");
// }
// //Question 4
// Console.WriteLine("Enter any word");
// string palindrome = Console.ReadLine();
// int j = palindrome.Length-1;
// bool isPalindrome = true;
// for (int i = 0; i < palindrome.Length ; i++)
// {
//  if (palindrome[i] != palindrome[j])
//  {
//     isPalindrome = false;
//  }
//  j--;
// }
// if (isPalindrome)
//  {
//     Console.WriteLine($"{palindrome} is palindrome");
//  }
//  else
//  {
//     Console.WriteLine($"{palindrome} is not palindrome");
//  }
 
// //Question 5
// Console.WriteLine("Enter a word : ");
// string reverseWord = Console.ReadLine();
// Console.WriteLine();
// Console.WriteLine("The word is been reversed");

// for (int i = reverseWord.Length-1 ; i >= 0; i--)
// {
//   Console.Write(reverseWord[i]);
// }
//Question 6
// Console.WriteLine("Enter a word");
// string userInput = Console.ReadLine();
// int letterCount = 0;
// string vowels = "aeiou";
// for (int i = 0 ; i < userInput.Length ; i++)
// {
//   for (int j = 0 ; j < vowels.Length ; j++)
//   {
//     if (char.ToLower(userInput[i]) == vowels[j])
//     {
//         letterCount++;
//     }
//   }
// }
// Console.WriteLine($"The number of vowels in {userInput} : {letterCount}");
// //Question 7
// string message = """
// Pick a number from the options below to perform a conversion
// 1. celsius to fahrenheit
// 2. fahrenheit to celsius
// """;
// Console.WriteLine(message);
// int option = int.Parse(Console.ReadLine());
// Console.Write("Enter the number to convert: ");
// double numberConversion = double.Parse(Console.ReadLine());
// Console.WriteLine();
//  double result;
// switch (option)
// {
//   case 1:
//     result = (numberConversion * (9/5)) + 32;
//     Console.WriteLine($"{numberConversion} to fahrenheit : {result}");
//     break;
//   case 2:
//     result = (numberConversion-32) * 5/9;
//     Console.WriteLine($"{numberConversion} to Celsius : {result}");
//     break;
//   default:
//    Console.WriteLine("Enter the valid options");
//     break;
// }
// //Question 8
// Console.WriteLine("Enter first Number");
// double firstNum = double.Parse(Console.ReadLine());
// Console.WriteLine("Enter second Number");
// double secondNum = double.Parse(Console.ReadLine());
// Console.WriteLine("Enter operator (+ - / *)");
// char operator = char.Parse(Console.ReadLine());
// double output;
// switch (operator)
// {
//   case '+':
//     output = firstNum + secondNum;
//     Console.WriteLine($"{firstNum} + {secondNum} = {output}");
//     break;
//   case '-':
//     output = firstNum - secondNum;
//     Console.WriteLine($"{firstNum} - {secondNum} = {output}");
//     break;
//   case '*':
//     output = firstNum * secondNum;
//     Console.WriteLine($"{firstNum} * {secondNum} = {output}");
//     break;
//   case '/':
//     output = firstNum / secondNum;
//     Console.WriteLine($"{firstNum} / {secondNum} = {output}");
//     break;
 
//   default:
//     Console.WriteLine("Enter a valid operator");
//     break;
// }
// //Question 9
// Console.WriteLine("Enter a sentence: ");
// string sentence = Console.ReadLine();
// string[] stringArray = sentence.Split(" ");
// string longestWord = "";
// for (int i = 0 ; i < stringArray.Length; i++)
// {
//   string currentWord = stringArray[i];
//   if (currentWord.Length > longestWord.Length)
//   {
//     longestWord = currentWord;
//   }
// }
// Console.WriteLine($"The longest word is: {longestWord}");
// //Question 10
// for(int i=1;i<=15;i++){
//   if(i%3==0 && i%5==0){
//     Console.WriteLine("FizzBuzz");
//   }
//   else if(i%3==0){
//       Console.WriteLine("Fizz");
//     }
//    else if(i%5==0){
//       Console.WriteLine("Buzz");
//     }
//     else{
//       Console.WriteLine(i);
//     }
// }

// //Question 11



// Console.WriteLine("Enter a number");
// int userInput = int.Parse(Console.ReadLine());
// int sum = 0;
// int i =1;

// while (i <= 6)
// {
//   sum+= userInput;
//   i++;
//  userInput++;
// }
// Console.WriteLine($"The sum of the next 5 numbers from {userInput - 5} is : {sum}");


// double sum = 0;
// for (var i = 1; i <= 10; i++)
// {
//   Console.WriteLine($"Enter Number {i}: ");
//   sum += double.Parse(Console.ReadLine());
// }
// Console.WriteLine($"The sum is : {sum}");
// Console.WriteLine($"The Average is : {sum/10}");
