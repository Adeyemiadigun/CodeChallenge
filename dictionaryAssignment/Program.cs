//Number 1


// Dictionary<string,int> studentGrade = new Dictionary<string,int>
// {
//   {"Mubarak",60},
//   {"Basit",80},
//   {"Warith",60},
//   {"Taiye",60},

// };

// int sum = 0;
// for (int i = 1 ; i < studentGrade.Count ; i++)
// {
//   var scores = studentGrade.ElementAt(i);
//   sum += scores.Value;
// }
// double average = sum / studentGrade.Count;
// Console.WriteLine($"The average score is : {average}");

// //Number 2
// Dictionary<string,int> product = new Dictionary<string,int>()
// {
//   {"Rice",2000},
//   {"Socks",400},
//   {"Bag",20000},
//   {"Coat",3000},
// };
// double priceSum = TotalProductPrice(product);
// Console.WriteLine($"The total price : {priceSum}");

// static double TotalProductPrice(Dictionary<string,int> product)
// {
//   double sum = 0;
//   foreach (var item in product)
//   {
//     sum += item.Value;
//   }
//   return sum;
// }
//Number 3

// Dictionary<string, int> cityPopulation = new Dictionary<string, int>()
// {
//   {"Lagos",25000000},
//   {"New York",40000000},
//   {"Liverpool",40000000},
// };
// int maxPopulation = 0;
// foreach (var item in cityPopulation)
// {
//   if(item.Value > maxPopulation)
//     maxPopulation = item.Value;
// }

// foreach (var item in cityPopulation)
// {
//   if(maxPopulation == item.Value)
//     Console.WriteLine($"{item.Key} : {item.Value} Population");
// }

//Number 4

// Dictionary<string,int> examScores = new Dictionary<string,int>
// {
//   {"Mubarak",60},
//   {"Basit",80},
//   {"Warith",60},
//   {"Taiye",60},

// };

// Console.WriteLine($"The Minimum score is : {MinScore(examScores)},");
// static  int MinScore(Dictionary<string,int> scores)
// {
//   int minScore = int.MaxValue;
//   foreach (var item in scores)
//   {
//     if (item.Value < minScore)
//       minScore = item.Value;
//   }
//   return minScore;
// }

//Number 5

// Dictionary<string,int> studentGrade = new Dictionary<string,int>
// {
//   {"Mubarak",60},
//   {"Basit",80},
//   {"Warith",60},
//   {"Taiye",60},

// };
// int sum = 0;
// int count = 0;
// foreach (var item in studentGrade)
// {
//   if(item.Value > 80)
//   {
//     sum += item.Value;
//     count++;
//   }
// }
// double average = sum / count;
// Console.WriteLine($"Average score of students above 80 = {average}");


//Number 6

// Dictionary<string, string> productCategories = new Dictionary<string, string>
// {
//   {"Rice","Food Stuff"},
//   {"Socks","Clothing"},
//   {"Bag","Fashion Accessories"},
//   {"Coat","Clothing"},
//   {"Tv","Electronics"},
//   {"Stabizer","Electronics"},
//   {"Coat","Clothing"},
// };
// Console.WriteLine("Enter category:");
// string category = Console.ReadLine();
// Console.WriteLine($"Number of product with {category} : {GetCategoryCount(productCategories,category)}");
// static int GetCategoryCount(Dictionary<string,string> product,string category)
// {

//   int count = 0;
//   foreach (var item in product)
//   {
//     if (item.Value == category)
//       count++;
//   }
//   return count;
// }

//Number 7


// Dictionary<string,string> phoneBook = new Dictionary<string,string>
// {
//   {"Mubarak","07088201223"},
//   {"Basit","08032438921"},
//   {"Warith","07032438921"},
//   {"Taiye","09032==56438921"},
// };

// foreach (var item in phoneBook)
// {
//   if(item.Value.Equals("07088201223"))
//    Console.WriteLine($"{item.Key} : {item.Value}");
// }

//Number 8

// Dictionary<string, int> products = new Dictionary<string, int>
// {
//   {"Rice",20},
//   {"Socks",10},
//   {"Bag",0},
//   {"Coat",30},
//   {"Tv",10},
//   {"Stabizer",0},
//   {"Coat",5},
// };
// foreach (var item in products)
// {
//   if(item.Value == 0)
//   {
//     Console.WriteLine($"{item.Key} is out of stock");
//   }
// }

//Number 9

// Dictionary<string, string> userAccount = new Dictionary<string, string>
// {
//   {"Adigun","qwerty123"},
//   {"Bash125","adigun231"},
//   {"Ghost","poiuyt1"}
// };
// Console.WriteLine("Enter username");
// string username = Console.ReadLine();
// Console.WriteLine(CheckUsername(userAccount,username));
// static string CheckUsername(Dictionary<string, string> userAccount, string username)
// {
//   if (userAccount.ContainsKey(username))
//     return $"{username} is already registered";
//   else
//     return $"{username} is available";

// }

//Number 10



// Dictionary<string,int> product1 = new Dictionary<string,int>()
// {
//   {"Book",2000},
//   {"Socks",400},
//   {"Chair",20000},
//   {"Decoder",3000}
// };
// Dictionary<string,int> product2 = new Dictionary<string,int>()
// {
//   {"Rice",2000},
//   {"Socks",400},
//   {"Bag",20000},
//   {"Coat",3000},
// };
// Dictionary<string,int> newDictionary = MergeProduct(product1, product2);
// foreach (var item in newDictionary)
// {
//   Console.WriteLine($"{item.Key} : {item.Value}");
// }
// static Dictionary<string,int> MergeProduct(Dictionary<string,int> product1, Dictionary<string,int> product2)
// {
//   return product1.Concat(product2).ToDictionary();
// }