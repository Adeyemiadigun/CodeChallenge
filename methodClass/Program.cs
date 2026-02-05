// Console.WriteLine("Enter first Number: ");
// double firstNum = double.Parse(Console.ReadLine());
// Console.WriteLine("Enter second Number: ");
// double secondNum = double.Parse(Console.ReadLine());

// Console.WriteLine(Sum(firstNum, secondNum));
// Console.WriteLine($"The maximum Number between {firstNum} and {secondNum} is: {Max(firstNum,secondNum)}");

// static string Sum(double num1, double num2)
// {
//   return $"{num1} + {num2} = {num1+num2}";
// }

// static double Max(double num1, double num2)
// {
//   return Math.Max(num1, num2);
// }

// double[] myArray = NumberCollection();
// for (int i=0 ; i < myArray.Length ; i++)
// {
//   if (i == 0) Console.Write("{");
//   Console.Write($"{myArray[i]},");
//   if (i == myArray.Length-1) Console.Write("}\n");
// }

// double result = SumAndAverage(myArray, out double average);
// Console.WriteLine($"The sum of the Array above is: {result} and The Average is: {average}  ");


// static double[] NumberCollection()
// {
//   Console.WriteLine("Input Array size");
//   int arraySize = int.Parse(Console.ReadLine());
//   double[] numbers = new double[arraySize];
//   for (int i = 0; i < numbers.Length; i++)
//   {
//     Console.WriteLine("Enter Your values");
//     numbers[i] = double.Parse(Console.ReadLine());

//   }
//   return numbers;

// }

// static double SumAndAverage(double[] num, out double average)
// {
//   average = 0;
//   double sum = 0;
//   for (int i = 0;i < num.Length ; i++)
//   {
//     sum += num[i];
//   }
//   average = sum/num.Length;
//   return sum;
// }





// int firstNum = Readint("First Number");
// int secondNum = Readint("second Number");
// int thirdNum = Readint("Third Number");
// //Console.WriteLine(HighestNum(firstNum,secondNum,thirdNum));
// Console.WriteLine($"{HighestNum(firstNum,secondNum,thirdNum)} is the greatest");

// static int HighestNum(int num1, int num2, int num3)
// {
//   int firstMax = Math.Max(num1,num2);
//   return Math.Max(firstMax,num3);
// }


// static int Readint(string message)
// {
//   Console.WriteLine($"Enter {message}: ");
//   return int.Parse(Console.ReadLine());
// }


// EvenNumbers();

// static void EvenNumbers()
// {
//   int count = 0;
//   for (int i = 1 ; i <= 20 ; i++)
//   {
//     if(i % 2 == 0)
//     {
//       Console.WriteLine(i);
//       count++;
//     }
//   }
//   Console.WriteLine($"The Number of Even Numbers is: {count}");
// }
//

// PrintArray();
// static void PrintArray()
// {
//   Console.WriteLine("Enter Array size");
//   int[] myArray = new int[int.Parse(Console.ReadLine())];
//   for (int i = 0 ; i < myArray.Length ; i++)
//   {
//     Console.WriteLine($"Enter value for index {i}");
//     myArray[i] = int.Parse(Console.ReadLine());
//   }
//   for (int i = 0; i < myArray.Length; i++)
//   {
//     if (i == 0) Console.Write("{");
//     Console.Write($"{myArray[i]},");
//     if (i == myArray.Length-1) Console.Write("}");
//   }
// }


internal class Program
{
  
        static void Add(int a, int b)
        {
            Console.WriteLine(a + b);
        }
        static void Add(double a, int b)
        {
            Console.WriteLine(a + b);
        }

        static void Add(int a, int b, int c)
        {
            Console.WriteLine(a + b + c);
        }
    public static void Main(string[] args)
    {
        Add(3.45,2);
    }

    
}