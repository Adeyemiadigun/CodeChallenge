// //Question 1
// Console.WriteLine("Enter a number to print it's Multiplication table: ");
// int multiNumber = int.Parse(Console.ReadLine());
// Console.WriteLine();
// for (var i = 1; i < 12; i++)
// {
//   Console.WriteLine($"{multiNumber} x {i} = {multiNumber * i}");
// }
// //Question 2
// label1:
// Console.WriteLine("Enter a Number between 1 and 10");
// int userInput = int.Parse(Console.ReadLine());
// if (userInput < 1 || userInput > 10 )
// {
// Console.WriteLine("Enter avalid Number");
// goto label1;
// }
// //Question 3
// for (var i = 1; i < 10; i++)
// {
//   if (i == 5) 
//   continue;
//   Console.WriteLine(i);

// }
// // Question 4
// for (var i = 1; i <= 100; i++)
// {
//   if (i % 5 == 0 && i % 7 == 0)
//   {
//     Console.WriteLine($"The first number divisible by 5 and 7 is: {i} ");
//     break;
//   }
// }
// //Question 5
// Random rand = new Random();
// bool isTrue = true;
// restart:
// int life = 5;
// while (isTrue) 
// {
//   if (life == 0)
//   {
//     Console.WriteLine("Do you want to continue (Y/N): ");
//     char response = char.Parse(Console.ReadLine());
//     if (char.ToLower(response) == 'y')
//     {
//     goto restart;
//     }
//     else
//     {
//       Console.WriteLine("Game Over");
//       isTrue = false;
//       break;
//     }
//   }
//   int numGenerated = rand.Next(1,51);
//   Console.WriteLine("Guess a Number: ");
//   int numberGuess = int.Parse(Console.ReadLine());
//   if (numberGuess == numGenerated)
//   {
//     Console.WriteLine("You guessed it right!!!");
//     break;
//   }
//   else if(numberGuess > numGenerated+10)
//   {
//     Console.WriteLine("Too High!!!");
//     life--;
//   }
//   else if(numberGuess < numGenerated-10)
//   {
//     Console.WriteLine("Too Low!!!");
//     life--;

//   }
//   else if(numberGuess > numGenerated-5 || numberGuess < numGenerated+5)
//   {
//     Console.WriteLine("You are close");
//     life--;

//   }
//   else
//   {
//     Console.WriteLine("Try again");
//   }

// }