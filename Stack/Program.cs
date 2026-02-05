// // Generic Stack it is a priotized type // LIFO
// //Case scenario  stack has three constructors
// Stack<int> stack = new Stack<int>();
// stack.Push(10);
// stack.Push(30);
// stack.Push(56);
// stack.Push(34);
// stack.Push(1);
// // stack.Push(null);
// Console.WriteLine(stack.Count);
// foreach (var item in stack)
// {
//   Console.WriteLine(item);
// }

// Console.WriteLine($"Deleted Element : {stack.Pop()}");
// Console.WriteLine($"Number of Element after deletion: {stack.Count}");


// foreach (var item in stack)
// {
//   Console.WriteLine(item);
// }

// Console.WriteLine($"DIsplaying the last Element : {stack.Peek()}");

// Console.WriteLine($"Number of Element after Peek: {stack.Count}");






//Push adds to the stack, pop removes, peek gets the last element 
// we cant use for loop for stack 


//Write a method to reverse a sentence word wise
// using stack
// string reverse = ReverseSentence("I am a boy");
// Console.WriteLine(reverse);
// static string ReverseSentence(string sentence)
// {
//  Stack<string> reverse = new Stack<string>(sentence.Split(" ")) ;
//  string stringReverse = "";
//   foreach (string word in reverse)
//   {
//     stringReverse += word + " "  ;
//   }
//   return stringReverse;
// }


static Stack<string> Register()
{
  Stack<string> stack = new Stack<string>();
  Console.WriteLine("Number of student in class:");
  int NoOfStudent = int.Parse(Console.ReadLine());

  for (var i = 1; i <= NoOfStudent; i++)
  {
    Console.WriteLine("Enter your Name: ");
     string name= Console.ReadLine();
     name = name + "," + DateTime.Now.ToString();
     stack.Push(name);
  }

  return stack;
}
;
PrintLastFiveStudent(Register());

static void PrintLastFiveStudent(Stack<string> students)
{
  int count = 0;
  foreach (string student in students)
  {
    Console.WriteLine(student);
    count++;
    if(count == 5 )
      break;
  }
}
