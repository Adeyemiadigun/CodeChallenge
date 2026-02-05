// namespace Program
// {
// class Program{
// public class Human
// {
//   public string Name;
//   public string Address;
//   public int Age;
//   public int Eyes;
//   public Human()
//   {

//   }
// }
//  public static void Main(string[] args)
// {
//   Human human = new Human();

//  Console.WriteLine(human);

// }


//   }
// }

// Calculator calc = new Calculator();

// Console.WriteLine(calc.CalculateSum(3,70));

// Console.WriteLine(Calculator.CalculateMultiplication(43,56));

// Lion leo = new Lion();
// // assing value using the object and the fileds
// leo.Name = "Musafa";
// leo.Age = 10;
// leo. Breed = "Desert";
//     Console.WriteLine($"the lion name is {leo.Name} it's age is {leo.Age} and the breed is {leo.Breed}");
//   // using object initializer

// Lion panthera = new Lion
// {
//   Name = "Simba",
//   Age = 10,
//   Breed = "Tropic"
// };
// leo.GetInfo(leo.Name,leo.Age,leo.Breed);
// leo.PrintInfo();
// leo.Roar();
// leo.Devor();
// leo.Hunting();

// panthera.PrintInfo();
// panthera.Roar();
// panthera.Devor();
// panthera.Hunting();

// Cat cat1 = new Cat();
// cat1.Age = 1;
// cat1.Name = "shellback";
// cat1.Breed = "hybrid";

// Console.WriteLine(cat1.Age);
// Console.WriteLine(cat1.Name);
// Console.WriteLine(cat1.Breed);
// cat1.Mew();

// Console.WriteLine("__________");
// Cat cat2 = new Cat(2);
// Console.WriteLine(cat2.Age);
// cat2.Mew();

// Console.WriteLine("__________");
// Console.WriteLine("__________");
// Cat cat3 = new Cat(3,"Scotfield");
// Console.WriteLine(cat3.Age);
// Console.WriteLine(cat3.Name);
// cat3.Mew();
// Console.WriteLine("__________");
// Cat cat4 = new Cat(4,"burrows","rut");
// Console.WriteLine(cat4.Age);
// Console.WriteLine(cat4.Name);
// Console.WriteLine(cat4.Breed);
// cat4.Mew();
// //example b
// //using  to string method to extract 

// Cat[] cats = {cat1, cat2,cat3, cat4};
// int serialNumber = 0;
// // ?? null checker
// Console.WriteLine("__________");
// Console.WriteLine("__________");
// Console.WriteLine("__________");

// foreach (Cat cat in cats)
// {
//   serialNumber++;
//   //Console.WriteLine(cat.ToString());
//   Console.WriteLine($"{serialNumber}, The cat name is {cat.Name ?? "Unnamed cat"} the age is {cat.Age ?? 0} and the breed is {cat.Breed ?? "Breed not Specified"}");
//   cat.Mew();
//   Console.WriteLine();
// }

// Dog firstDOg = new Dog();
// Console.WriteLine("Enter first dog name");
// firstDOg.Name = Console.ReadLine()!;
// Console.WriteLine("Enter second dog name");
// Dog secondDog = new Dog(Console.ReadLine());

// Dog thirdDog = new Dog();
// Dog[] dogs = [firstDOg,secondDog,thirdDog];
// foreach (Dog dog in dogs)
// {
// Console.WriteLine("__________");

//   if (dog.Name == null)
//   {
//    string defaulName = dog.Name == null ? "Jack" : "";
//    dog.Name = defaulName;
//   }
//   dog.Bark();
// }




// public class Calculator
// {

//   public int CalculateSum(int no1, int no2)
//   {
//     return no1 + no2;
//   }
//   public static int CalculateMultiplication(int no1, int no2)
//   {
//     return no1 * no2;
//   }
// }





// public class Lion 
// {
//   public string Name;
//   public int Age;
//   public string Breed;
//   public string Color;
//   public string Eyes;
//   public string Head;
//   public void Roar()
//   {
//     Console.WriteLine($"{Name} roar like storm");
//   }
//   public void Hunting()
//   {
//     Console.WriteLine($"{Name} it fierce at hunting");
//   }
//   public void Devor()
//   {
//     Console.WriteLine($"{Name} devor it's prey mercilessly");
//   }
//   public void PrintInfo()
//   {
//     Console.WriteLine($"the lion name is {Name} it's {Age} and the breed is {Breed}");
//   }
//   public void GetInfo(string name, int age, string breed)
//   {
//     Console.WriteLine($"the lion name is {name} it's age is {age} and the breed is {breed}");
//   }

// }




// public class Cat
// {
//   public int? Age;
//   public string Name;
//   public string Breed;

//   public Cat()
//   {

//   }
//   public Cat (int age)
//   {
//     Age = age;
//   }
//   public Cat (int age , string name)
//   {
//     Age = age;
//     Name = name;
//   }
//   public Cat (int age, string name, string breed)
//   {
//     Age = age;
//     Name = name;
//     Breed = breed;
//   }
//   public void Mew()
//   {
//     Console.WriteLine($"{Name} mew miau miau");
//   }
// }



// public class Dog
// {
//   public string Name;
//   public Dog()
//   {

//   }
//   public Dog (string name)
//   {
//     this.Name = name;
//   }
//   public void Bark()
//   {
//     Console.WriteLine($"{Name} bark: Wow-wow!");
//   }
// }



// Student .RegisterMutiple();
// Student.PrintDetails();
// Bank bank1 = new Bank();
// bank1.SetAmount(-1000);

// Console.WriteLine(bank1.GetAmount());

// Banks bk = new Banks();
// bk.Amount= 1000;

// Console.WriteLine($"Your acct balance is : {bk.Amount}");

// Employee employee = new Employee();
// employee.Id = 101;
// employee.Name = "Prayana";
// employee.Age = 101;
// employee.Address = "BBSR, Odisha , India" ;
// Console.WriteLine("Employee details: ");
// Console.WriteLine($"id: {employee.Id}");
// Console.WriteLine($"name: {employee.Name}");
// Console.WriteLine($"Age: {employee.Age}");
// Console.WriteLine($"Address: {employee.Address}");


// instantiating a class with its parent costructor.
// Child child = new Child("mubarak","Adigun","Adeyemi","Osun State");
// Child child = new Child("Adeyemi","Osun State");

// child.PrintDetails();





// public class Student 
// {
//   private static Student[] students = new Student[5];

//   public int Age;
//   public string Name;
//   public string Address;
//   private static int count;
//   public Student(int age, string name, string address)
//   {
//     count++;
//     Age = age;
//     Name = name;
//     Address = address;
//   }
//   public static void RegisterMutiple()
//   {
//     Console.WriteLine("how many students do u want to register");
//     int numberOfStudents = int.Parse(Console.ReadLine()!);
//     if (numberOfStudents <= students.Length && numberOfStudents > 0)
//     {
//         for (int i = 0 ; i < numberOfStudents ; i++ )
//         {
//             RegisterSingleStudent();
//         }
//     }
//     else
//     {
//         Console.WriteLine("out of registration range, you can not register student");
//     }
//   }

//   private static void RegisterSingleStudent()
//   {
//     Console.Write($"Enter your name: ");
//     string newName = Console.ReadLine()!;
//     Console.WriteLine($"Enter your address: ");
//     string newAddress = Console.ReadLine()!;
//     Console.WriteLine($"Enter the age of the student: ");
//     int newAge = int.Parse(Console.ReadLine()!);
//     var student = new Student(newAge,newName,newAddress);

//     students[count - 1] = student ;
//   }

//   public static void PrintDetails()
//   {
//     foreach(var item in students)
//     {
//       if (item == null)
//         return;

//       Console.WriteLine($"Your name is : {item.Name} \n Your age is: {item.Age}\n Your address is : {item.Address}");
//       Console.WriteLine();
//     }
//   }

// }
      

// public class  Bank
// {
//   private int Amount;
//   public int GetAmount()
//   {  
//       return Amount;
//   }
//   public void SetAmount(int amount)
//   {
//     if (amount > 0)
//     {
//       this.Amount = amount;
//     }
//     else 
//     {
//       Console.WriteLine("Please pass a positive amount");
//     }
//   }
// }



//accessor method 

// public class Banks
// {
//   private double _Amount;
//   public double Amount 
//   {
//     get
//     {
//         return _Amount;
//     }
//     set 
//     {
//       if (value < 0)
//       {
//         Console.WriteLine("Please pass a positive valu");
//       }
//       else
//       {
//           _Amount = value;
//       }
//     }
//   }
// }



// public class Employee
// {
//   public int Id {get;set;}
//   public int Age {get;set;}

//   public string? Name {get;set;}

//   public string? Address {get;set;}

// }





// inheritance  parent is without an implemented  constructor

// public class Parent
// {
//     public string FamilyName = "Abegunde";
//     public string StateOfOrigin = "Oyo State";


//     public void Sleeping()
//     {
//       Console.WriteLine("I snour when i sleep");
//     }
// }

// public class Child : Parent 
// {
//   public string FirstName;
//   public string MiddleName;

//   public Child (string firstName, string middleName)
//   {
//     FirstName = firstName;
//     MiddleName = middleName;
//   }

//   public void PrintDetails()
//   {
//       Console.WriteLine($"my family name is {FamilyName} my state of origin is {StateOfOrigin} my full name is : {FamilyName} {FirstName} {MiddleName};");

//       Sleeping();
//   }
// }
// 



// public class Parent
// {
//     public string FamilyName = "Abegunde";
//     public string StateOfOrigin = "Oyo State";

//     public Parent (string familyName, string stateOfOrigin)
//     {
//       FamilyName = familyName;
//       StateOfOrigin = stateOfOrigin;
//     }

//     public void Sleeping()
//     {
//       Console.WriteLine("I snour when i sleep");
//     }
// }

// public class Child : Parent 
// {
//   public string FirstName;
//   public string MiddleName;

//   public Child (string firstName, string middleName,string familyName, string stateOfOrigin) : base( familyName,  stateOfOrigin)
//   {
//       FirstName = firstName;
//       MiddleName = middleName;
//       FamilyName = familyName;
//       StateOfOrigin = stateOfOrigin;
//   }

//   public void PrintDetails()
//   {
//       Console.WriteLine($"my family name is {FamilyName} my state of origin is {StateOfOrigin} my full name is : {FamilyName} {FirstName} {MiddleName};");

//       Sleeping();
//   }
// }

// inheritace using implemented constructor on d child because it must have a constructor that refers to the constructor in the parent 

// public class Parent
// {
//     public string FamilyName = "Abegunde";
//     public string StateOfOrigin = "Oyo State";

//     public Parent (string familyName, string stateOfOrigin)
//     {
//       FamilyName = familyName;
//       StateOfOrigin = stateOfOrigin;
//     }

//     public void Sleeping()
//     {
//       Console.WriteLine("I snour when i sleep");
//     }
// }

// public class Child : Parent 
// {
//   public string? FirstName;
//   public string? MiddleName;

//     public Child(string familyName, string stateOfOrigin) : base(familyName, stateOfOrigin)
//     {
//       FamilyName = familyName;
//       StateOfOrigin = stateOfOrigin;
//     }

//     public void PrintDetails()
//   {
//       Console.WriteLine($"my family name is {FamilyName} my state of origin is {StateOfOrigin} my full name is : {FamilyName} {FirstName} {MiddleName};");

//       Sleeping();
//   }
// }



// abstraction

//with interface


// IShape circle = new Circle(10);
// IShape triangle = new Triangle(10,5);
// IShape rectangle = new Rectangle(20,15);

// Console.WriteLine(circle.GetName());
// Console.WriteLine(circle.GetArea());
// Console.WriteLine("------------------");
// Console.WriteLine(triangle.GetName());
// Console.WriteLine(triangle.GetArea());
// Console.WriteLine("------------------");

// Console.WriteLine(rectangle.GetName());
// Console.WriteLine(rectangle.GetArea());



// public  interface IShape
// {
//   public double GetArea();
//   public string GetName();
// }

// public class Circle : IShape
// {
//   public int Radius {get; set;}
//   public string Name;

//   public Circle (int radius)
//   {
//     Radius = radius;
//     Name = "Cirsle";
//   }

//   public double GetArea()
//   {
//     return Math.PI*(Radius*2);
//   }
//   public string GetName()
//   {
//     return Name;
//   }

// }


// public class Triangle : IShape
// {
//   public int Height {get; set;}
//   public string Name;
//   public int Base {get; set;}

//   public Triangle (int height, int b)
//   {
//     Height = height;
//     Name = "Triangle";
//     Base = b;
//   }

//   public double GetArea()
//   {
//     return 1/2 * (Base * Height);
//   }
//   public string GetName()
//   {
//     return Name;
//   }

// }


// public class Rectangle : IShape
// {
//   public int Length {get; set;}
//   public string Name;
//   public int Base {get; set;}

//   public Rectangle (int lenght, int b)
//   {
//     Length = lenght;
//     Name = "Triangle";
//     Base = b;
//   }

//   public double GetArea()
//   {
//     return Length * Base;
//   }
//   public string GetName()
//   {
//     return Name;
//   }

// }