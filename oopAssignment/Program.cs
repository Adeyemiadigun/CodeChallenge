House house1 = new House();
Console.WriteLine("Enter owners name");
house1.OwnersName = Console.ReadLine()!;
Console.WriteLine("Enter House address");
house1.Address = Console.ReadLine();
Console.WriteLine("Enter Building type");
house1.BuildingType = Console.ReadLine();

house1.PrintInfo();
Console.WriteLine("Enter owners name");
House house2 = new House(Console.ReadLine());

Console.WriteLine("Enter owners name");
string owners3 = Console.ReadLine();
Console.WriteLine("Enter House address");
string houseName3 = Console.ReadLine();

House house3 = new House(owners3,houseName3);


Console.WriteLine("Enter owners name");
string owners4 = Console.ReadLine();
Console.WriteLine("Enter House address");
string houseName4= Console.ReadLine();
Console.WriteLine("Enter building type");
string houseBuildingType4= Console.ReadLine();
House house4 = new House(owners4,houseName4,houseBuildingType4);

House[] houses = [house1,house2,house3,house4];
foreach (House house in houses)
{
     Console.WriteLine($"{house.OwnersName ?? "undefined"} is the owner of {house.BuildingType ?? "undefied"} with the address of {house.Address ?? "undefied"}");

}

Animal animal1 = new Animal();
Console.WriteLine("Enter animal name");
animal1.Name = Console.ReadLine()!;
Console.WriteLine("Enter animal classification");
animal1.AnimalClassification = Console.ReadLine();
Console.WriteLine("Enter animal sound");
animal1.Sound = Console.ReadLine();
animal1.PrintInfo();

Console.WriteLine("-------------");
Console.WriteLine("Enter animal name");
string animalName2 = Console.ReadLine();
Console.WriteLine("Enter animal name");
string animalSound2 = Console.ReadLine();
Animal animal2 = new Animal(animalName2,animalSound2);


Console.WriteLine("-------------");
Console.WriteLine("Enter animal name");
string animalName3 = Console.ReadLine();
Console.WriteLine("Enter animal name");
string animalSound3 = Console.ReadLine();
Console.WriteLine("Enter animal classification");
string animalClass3 = Console.ReadLine();
Animal animal3 = new Animal(animalName3,animalSound3,animalClass3);

Animal[] animals = [animal1,animal2,animal3];
foreach (Animal animal in animals)
{
      Console.WriteLine($"{animal.Name ?? "undefied"} is classified into {animal.AnimalClassification ?? "undefied"} and it gives {animal.Sound ?? "undefied"} sound");
  
}

Car car1 = new Car();
Console.WriteLine("Enter car name");
car1.Name = Console.ReadLine()!;
Console.WriteLine("Enter car Model");
car1.ModelName = Console.ReadLine();
Console.WriteLine("Enter car wheel type");
car1.WheelType = Console.ReadLine();
car1.PrintInfo();

Console.WriteLine("-------------");
Console.WriteLine("Enter car name");
string car2Name = Console.ReadLine();
Console.WriteLine("Enter model name");
string car2Model = Console.ReadLine();

Car car2 = new Car(car2Name,car2Model);


Console.WriteLine("-------------");
Console.WriteLine("Enter car name");
string car3Name = Console.ReadLine();
Console.WriteLine("Enter car Model");
string car3Model = Console.ReadLine();
Console.WriteLine("Enter car wheel type");
string car3Wheel = Console.ReadLine();
Car car3 = new Car(car3Name,car3Model,car3Wheel);

Car[] cars = [car1,car2,car3];
foreach (Car car in cars)
{
  car.PrintInfo();
}


public class House
{
  public string OwnersName;
  public string Address;
  public string BuildingType;


  public House()
  {

  }
  public House (string name)
  {
    OwnersName = name;
  }
  public House(string name, string address)
  {
    OwnersName = name;
    Address = address;
  }
  public House(string name, string address, string buildingType)
  {
    OwnersName = name;
    Address = address;
    BuildingType = buildingType;
  }

  public void PrintInfo()
  {
    Console.WriteLine($"{OwnersName} is the owner of {BuildingType} with the address of {Address} ");
  }
}
public class Animal
{
  public string Name;
  public string AnimalClassification;
  public string Sound;


  public Animal()
  {

  }
  public Animal (string name,string sound)
  {
    Name = name;
    Sound = sound;
  }
  public Animal(string name, string classification,string sound)
  {
    Name = name;
    AnimalClassification = classification;
    Sound = sound;

  }
  public void PrintInfo()
  {
    Console.WriteLine($"{Name} is classified into {AnimalClassification} and it gives {Sound} sound");
  }
}





public class Car
{
  public string Name;
  public string ModelName;
  public string WheelType;
  


  public Car()
  {

  }
  public Car (string name,string wheelType)
  {
    Name = name;
    WheelType = wheelType;
  }
  public Car(string name, string modelName,string wheelType)
  {
    Name = name;
    ModelName = modelName;
    WheelType = wheelType;
  }
  public void PrintInfo()
  {
    Console.WriteLine($"{Name ?? "undefied"} is of {ModelName ?? "undefied"} model and the wheel type of {WheelType ?? "undefied"}");
  }
}


