// Console.WriteLine("Enter an option to calculate the area of shape\n 1-Triangle \n 2 -Rectangle\n 3- Circle");
// int option = int.Parse(Console.ReadLine());
// switch (option)
// {
//   case 1:
//     Console.WriteLine("Enter Base");
//     double bas = double.Parse(Console.ReadLine());
//     Console.WriteLine("Enter Height");
//     double height = double.Parse(Console.ReadLine());
//     double result = 1 /2 * (bas * height);
//     Console.WriteLine($"The area of the triangle is {result}");
//     break;
//   case 2:
//     Console.WriteLine("Enter Base");
//     double breadth = double.Parse(Console.ReadLine());
//     Console.WriteLine("Enter Height");
//     double length = double.Parse(Console.ReadLine());
//     double result2 = length * breadth;
//     Console.WriteLine($"The area of the rectangle is {result2}");
//     break;
//   case 3:
//     Console.WriteLine("Enter Radius");
//     double radius = double.Parse(Console.ReadLine());
//     double result3 = Math.PI * (radius * 2);
//     Console.WriteLine($"The area of the Circle is {result3}");
//     break;
//   default:
//     Console.WriteLine("Invalid input");
//     break;
// }

// Console.WriteLine("Enter day of the week 1-7(1 for monday... -- 7 for sunday)");
// int day = int.Parse(Console.ReadLine());
// int dayUntilWeekend =0;
// switch (day)
// {
//   case 1:
//     dayUntilWeekend = 5;
//     break;
//   case 2:
//     dayUntilWeekend = 4;
//     break;
//   case 3:
//     dayUntilWeekend = 3;
//     break;
//   case 4:
//     dayUntilWeekend = 2;
//     break;
//   case 5:
//     dayUntilWeekend = 1;
//     break;
//   case 6:
//   case 7:
//     dayUntilWeekend = 0;
//     break;
//   default:
//     Console.WriteLine("Invalid input");
//     break;
// }
// if (dayUntilWeekend != 0)
// Console.WriteLine($"days until weekend : {dayUntilWeekend}");


// Console.WriteLine("Enter weigth of package(1-5)");
// int weight = int.Parse(Console.ReadLine());
// int cost = 0;
// switch (weight)
// {
//   case 1:
//     cost = 5;
//     break;
//   case 2:
//     cost = 10;
//     break;
//   case 3:
//     cost = 15;
//     break;
//   case 4:
//     cost = 20;
//     break;
//   case 5:
//     cost = 25;
//     break;
//   default:
//   Console.WriteLine("invalid input");
//     break;
// }
// if (cost != 0)
//    Console.WriteLine($"Cost for the weight of {weight}kg is : {cost}");

// Console.WriteLine("Enter a number (1-5)");
// int num = int.Parse(Console.ReadLine());
// int factorial ;
// switch (num)
// {
//   case 5:
//     factorial = 5*4*3*2*1;
//     Console.WriteLine($"The factorial of {num} is : {factorial}");
//     break;
//   case 4:
//     factorial = 4 * 3 * 2 * 1;
//     Console.WriteLine($"The factorial of {num} is : {factorial}");
//     break;
//   case 3:
//     factorial = 3 * 2 * 1;
//     Console.WriteLine($"The factorial of {num} is : {factorial}");
//     break;
//   case 2:
//     factorial = 2 * 1;
//     Console.WriteLine($"The factorial of {num} is : {factorial}");
//     break;
//   case 1:
//     factorial = 1;
//     Console.WriteLine($"The factorial of {num} is : {factorial}");
//     break;
//   default:
//     Console.WriteLine("Invalid input");
//     break;
// }


// Console.WriteLine("Enter the month (1-12)");
// int month = int.Parse(Console.ReadLine());
// int dayOfTheMonth = 0;
// switch (month)
// {
//   case 1:
//   case 3:
//   case 5:
//   case 7:
//   case 8:
//   case 10:
//   case 12:
//     dayOfTheMonth = 31;
//     break;
//   case 9:
//   case 4:
//   case 6:
//   case 11:
//     dayOfTheMonth = 30;
//     break;
//   case 2:
//     Console.WriteLine("Is it a leap year (yes/no)");
//     string reply = Console.ReadLine().ToLower();
//     if(reply == "yes")
//       dayOfTheMonth = 29;
//     if(reply == "no")
//       dayOfTheMonth = 28;
//     break;
//   default:
//     Console.WriteLine("Invalid input");
//     break;
// }

// Console.WriteLine("Enter an option to calculate the area of shape\n 1-Triangle \n 2 -Rectangle\n 3- Circle");
// int option = int.Parse(Console.ReadLine());
// switch (option)
// {
//   case 1:
//     Console.WriteLine("Enter Base");
//     double bas = double.Parse(Console.ReadLine());
//     Console.WriteLine("Enter Height");
//     double height = double.Parse(Console.ReadLine());
//     double result = 1 /2 * (bas * height);
//     Console.WriteLine($"The area of the triangle is {result}");
//     break;
//   case 2:
//     Console.WriteLine("Enter Base");
//     double breadth = double.Parse(Console.ReadLine());
//     Console.WriteLine("Enter Height");
//     double length = double.Parse(Console.ReadLine());
//     double result2 = length * breadth;
//     Console.WriteLine($"The area of the rectangle is {result2}");
//     break;
//   case 3:
//     Console.WriteLine("Enter Radius");
//     double radius = double.Parse(Console.ReadLine());
//     double result3 = Math.PI * (radius * 2);
//     Console.WriteLine($"The area of the Circle is {result3}");
//     break;
//   default:
//     Console.WriteLine("Invalid input");
//     break;
// }


// Console.WriteLine("Enter a number between (1-10)");
// int input = int.Parse(Console.ReadLine());
// int sum = 0 ;

// switch (input)
// {
//   case 1:
//     sum += 1  ;
//     break;
//   case 2:
//     sum = 2 + 1;
//     break;
//   case 3:
//     sum = 3 + 2 + 1;
//     break;
//   case 4:
//     sum = 4 + 3 + 2 + 1;
//     break;
//   case 5:
//     sum = 5 + 4 + 3 + 2 + 1;
//     break;
//   case 6 :
//     sum = 6 + 5 + 4 + 3 + 2 + 1;
//     break;
//   case 7:
//     sum = 7 + 6 + 5 + 4 + 3 + 2 + 1;
//     break;
//   case 8:
//     sum = 8 + 7 + 6 + 5 + 4 + 3 + 2 + 1;
//     break;
//   case 9:
//     sum = 9 + 8 + 7 + 6 + 5 + 4 + 3 + 2 + 1;
//     break;
//   case 10:
//     sum = 10 + 9 + 8 + 7 + 6 + 5 + 4 + 3 + 2 + 1;
//     break;
//   default:
//     Console.WriteLine("Ivalid Input");
//     break;
// }
// if(sum != 0)
//  Console.WriteLine($"sum of {input} - 1 : {sum} ");



// Console.WriteLine("Enter time of the day (morning,afternoon or evening) to get discount");
// string time = Console.ReadLine().ToLower();


// double purchase = 0.0;
// double discount = 0.0;


// switch (time)
// {
//   case "morning":
//     discount = 10;
//     Console.WriteLine("Enter amount");
//     purchase = double.Parse(Console.ReadLine());
//     purchase *= discount/100;
//     break;
//   case "afternoon":
//     discount = 15;
//     Console.WriteLine("Enter amount");
//     purchase = double.Parse(Console.ReadLine());
//     purchase *= discount / 100;
//     break;
//   case "evening":
//     discount = 5;
//     Console.WriteLine("Enter amount");
//     purchase = double.Parse(Console.ReadLine());
//     purchase *= discount / 100;
//     break;
//   default:
//     Console.WriteLine("Invalid input");
//     break;
// }

// if (discount != 0)
//   Console.WriteLine($"after discount the amount of purchase is : {purchase}");



// Console.WriteLine("Enter option to calculate volume\n 1.Cube 2.Sphere 3.Cylinder");
// int shape = int.Parse(Console.ReadLine());

// switch (shape)
// {
//   case 1:
//     Console.WriteLine("Enter lenght of one side");
//     double lenght = double.Parse(Console.ReadLine());
//     Console.WriteLine($"the volume of the cube is {Math.Pow(lenght,3)}");
//     break;
//   case 2:
//     Console.WriteLine("Enter radius");
//     double radius = double.Parse(Console.ReadLine());
//     double result = 4/3 * Math.PI * Math.Pow(radius,3);
//     Console.WriteLine($"the volume of the sphere is {result}");
//     break;
//   case 3:
//     Console.WriteLine("Enter radius");
//     double rad = double.Parse(Console.ReadLine());
//     double result2 = Math.PI * Math.Pow(rad, 2);
//     Console.WriteLine($"the volume of the cylinder is {result2}");
//     break;
//   default:
//     Console.WriteLine($"invalid input");
//     break;
// }


// Console.WriteLine("Enter first Number:");
// double firstNum = double.Parse(Console.ReadLine());

// Console.WriteLine("Enter second Number:");
// double secondNum = double.Parse(Console.ReadLine());

// Console.WriteLine("ENter third Number:");
// double thirdNum = double.Parse(Console.ReadLine());

// Console.WriteLine("Enter option: 1 to calculate average");
// int option = int.Parse(Console.ReadLine());

// switch (option)
// {
//   case 1:
//     double average = (firstNum + secondNum + thirdNum ) / 3.0;
//     Console.WriteLine($"The average of the three numbers is : {average}");
//     break;
//   default:
//     Console.WriteLine("Invalid input");
//     break;
// }
