using System.Collections.Generic;
using System.Collections;
// non-generic collection it can contain different type of data 

// boxing conversion from value type to reference type or object 

// disadvantage of non generic is time complexity
// underneath we av array working 

// GEneric
// <T>

// list stact queue dictionary hash set sortedset


/* 
index base 
key value
priotized type
 */

 /* 
 List<T> 
 List<T> variableName = new List <T>()

 instead of length we use count 
  */
// List<int> intList = new List<int>();
// intList.Add(10);

// all collection has object intializer

// any collection that does not have add method can not use add method

// List<string> names = new List<string>{"ade","kafaya","sumonu"};

// foreach (var name in names)
// {
  
// }


// List<int> intList = new List<int>();
// intList.Add(23);
// intList.Add(2);
// intList.Add(4);
// intList.Add(18);
// intList.Add(90);

// Console.WriteLine(intList[0]);
// Console.WriteLine(intList[1]);
// Console.WriteLine(intList[2]);
// Console.WriteLine(intList[3]);
// Console.WriteLine(intList[4]);

// Console.WriteLine();

// foreach (var item in intList)
// {
//   Console.WriteLine(item);
// }


//   Console.WriteLine();


// List<int> intList2 = new List<int> {12,34,2,56,7};
// Console.WriteLine(intList2[0]);
// Console.WriteLine(intList2[1]);
// Console.WriteLine(intList2[2]);
// Console.WriteLine(intList2[3]);
// Console.WriteLine(intList2[4]);

// foreach (var item in intList2)
// {
//   Console.WriteLine(item);
// }

// for (var i = 0; i < intList2.Count; i++)
// {
//   Console.WriteLine(intList2[i]);
// }

// List<int> newList = new List<int> {12,34,2,56,7};

// intList.AddRange(newList);

// List<string> nations = new List<string>{"Adigun","atanda","aremu"};

// List<string> newNation = new List<string>{"abanise","dave"};


// nations.AddRange(newNation);


// foreach (var item in nations)
// {
//   Console.WriteLine(item);
// }

//u can only insert at the middle u cant insert at tan out of range index index that does not exist


//list of int insert a single element into d ist and inser multiple element into the list

// List<int> intList = new List<int>{1,6,7,8,9,10};
// intList.Insert(1,2);

// foreach (var item in intList)
// {
//   Console.WriteLine(item);
// }


// Console.WriteLine("---------------");

// List<int> intList2 = new List<int>{3,4,5};
// intList.InsertRange(2,intList2);

// for (var i = 0; i < intList.Count; i++)
// {
//   Console.WriteLine(intList[i]);
// }


// Console.WriteLine("---------------");

// // remove a specific element, remove at an index, remove range and 

// //remove
// if(intList.Contains(5))
//   intList.Remove(5);
// else
//   Console.WriteLine("The element does not exist in the collection");

// for (var i = 0; i < intList.Count; i++)
// {
//   Console.WriteLine(intList[i]);
// }

// //remove any value == 2

// for (var i = 0; i < intList.Count; i++)
// {
//    if(intList[i] == 2)
//     intList.Remove(intList[i]);
// }


// List<int> intList = [2,3,4,2,5,2,6,7];

// for (var i = 0; i < intList.Count; i++)
// {
//   if(intList[i] == 2)
//     intList.Remove(intList[i]);
// }


// foreach (var item in intList)
// {
//   Console.WriteLine(item);
// }

//RemoveAt == remove at a specific index
// removing a value through the index
// intList.RemoveAt(0)

// values.Clear() clears everything from the list

// dictionary
// key value pair 
//one array holds the key and the other hold the value mapping d key to the value at the same index, all this is done underneath. we only work with values and its keys.




// Dictionary<string,int> dico = new Dictionary<string,int> 
// {
//   {"one",1},
//   {"two",2},
//   {"three",3},
//   {"four",4},
//   {"five",5}
// };

// foreach (KeyValuePair<string, int>  item in dico)
// {
//   Console.WriteLine($"{item.Key} : {item.Value}");
// }
// Console.WriteLine("----------------");
// for (int i = 0; i < dico.Count; i++)
// {
//     //Console.Write(myDic[i]);
//     // KeyValuePair<int, string> pair = dico.ElementAt(i);
//     // print the values in square bracket
//     //Console.WriteLine(myDic.ElementAt(i));
//     // Console.WriteLine(pair.Key + ": " + pair.Value);
//     string key = dico.Keys.ElementAt(i);
//     int value = dico[key];
//     Thread.Sleep(100);
//  }

        // Dictionary<int, string> myDic = new()
        // {
        //   //key value pair
        //   {1, "mubarak"},
        //   {2, "Adeyemi"},
        //   {3, "Farooqu"},

        // };

        // myDic[4] = "Adigun";
        // for (int i = 0; i < myDic.Count; i++)
        // {
        //     //Console.Write(myDic[i]);
        //     KeyValuePair<int, string> pair = myDic.ElementAt(i);
        //     // print the values in square bracket
        //     //Console.WriteLine(myDic.ElementAt(i));
        //     Console.WriteLine(pair.Key + ": " + pair.Value);
        //     Thread.Sleep(100);
        // }

        // foreach (KeyValuePair<int, string> item in myDic)
        // {
        //     Console.WriteLine(item.Key + ": " + item.Value);
        // }






Dictionary<string,int> dico = new Dictionary<string,int> 
{
  {"one",1},
  {"two",2},
  {"three",3},
  {"four",4},
  {"five",5}
};
Console.WriteLine(dico["one"]);
Console.WriteLine(dico["two"]);
Console.WriteLine(dico["three"]);
Console.WriteLine(dico["four"]);
Console.WriteLine(dico["five"]);



Console.WriteLine("----------------");

foreach (KeyValuePair<string, int>  item in dico)
{
  Console.WriteLine($"{item.Key} : {item.Value}");
}
Console.WriteLine("----------------");


for(int i =0 ; i < dico.Count; i++)
{
  string key = dico.Keys.ElementAt(i);
  int value = dico[key];
  Console.WriteLine($"{key} : {value}");
}

/* .Remove 
.Contain value 
.clears */

