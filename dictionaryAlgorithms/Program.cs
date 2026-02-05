// Console.WriteLine("Enter a word");
// string word = Console.ReadLine()!;
// Dictionary<char, int> storage = Getcount(word);

// foreach (var item in storage)
// {
//   Console.WriteLine($"{item.Key} : {item.Value}");
// }


// Dictionary<char,int> Getcount(string word)
// {
//   Dictionary<char,int> storage = new Dictionary<char, int>();
//   foreach (char item in word)
//   {
//     if(storage.ContainsKey(item))
//     {
//       storage[item] ++; 
//     }
//     else
//     {
//       storage.Add(item, 1);
//     }
//   }
//   return  storage;
// }


bool flag = true;
Dictionary<string,int> orders = new Dictionary<string, int>();
while (flag)
{
  Console.WriteLine("what do you wnat to buy");
  string stock = Console.ReadLine();
  Console.WriteLine($"what quantity of {stock} do you want to buy");
  int qty = int.Parse(Console.ReadLine());
  if(orders.ContainsKey(stock))
  {
    orders[stock] += qty; 
  }
  else
  {
    orders.Add(stock, qty);
  }

  Console.WriteLine("what do you what to  buy again (Yes/No)");
  if (Console.ReadLine().ToLower() == "no")
    flag = false;
}



