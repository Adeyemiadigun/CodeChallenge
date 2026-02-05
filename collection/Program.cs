
/*                                      collection
                                         ||
                   ------------------------------------------------------------------
                   ||              ||                   ||                        ||
                index based     key value pair      priotized (FIFO or LIFO)     specialized */

/* In index based the internal index is auto generated --- types -- array and list 
In key value pair we use some kind of keys to identify and access the record --types -- Hash-table, dictionary, sortedList.
The priotized collections helpes to access the elements in a particular sequence -- types -- Queue(FIFO), Stack(LIFO)
specialized are designed for specific purpose types -- hybrid which starts from list to hash-table. */

/* The collections are from system.collections namespace 

Non-Generic collection => system.collections -- Array,ArrayList, Hash Table
Generic collection => system.collections.Generic

Array                   vs         list
fixed length                  no fixeed length
fixed type                    no fixed type

List<T> Generic list 

ArrayList is a non generic collection class dat work as a array nd allows dynamic sizing, deleting and inserting of elements 
used to store elements of unknown datatype. i.e stores values of different datatypes

Non generic means they are not type strict

 */
// ArrayList inherits IList
using System.Collections;
// Non-Generic collections.
// ArrayList myArrayList = new ArrayList();
//  myArrayList.Add(101);
//  myArrayList.Add("John");
//  myArrayList.Add(158.3);
//  myArrayList.Insert(2,123);
//  // .Remove() .Count

//  int Id = (int)myArrayList[0]!;


//  foreach (var item in myArrayList)
//  {
//    Console.WriteLine(item);
//  }
//    Console.WriteLine("................");

// for (int i = 0; i < myArrayList.Count; i++ )
// {
//    Console.WriteLine(myArrayList[i]);
// }

//Hash-Table  coverts the inputs to hashcode
//inherits IDictionary
// ArrayList                        vs         HashTable
// access value through index               access values through their specific key

// Hashtable myHashTable = new Hashtable()
// {
//    {"name","Adigun"},
//    {"id",109},
//    {"age",40}
// };
// Console.WriteLine(myHashTable["name"]);
// // foreach (var item in myHashTable)
// // {
// //    Console.WriteLine(item);
// // }

// // any thing that inherits from IDictionary can use DictionaryEntry
// myHashTable.Remove("age");
// foreach (DictionaryEntry item in myHashTable)
// {
//    Console.WriteLine($"{item.Key} : {item.Value}");
// }
// // declare assign retrieve remove



// Stack and Queue They cannot be assigned to in a whole
// Stack stack = new Stack();

// stack.Push("Fundamental");
// stack.Push("C#");
// stack.Push(102);
// stack.Push(true);
// stack.Push(78.9);
// // to remove using LIFO last in first out
// stack.Pop();
// // to pick or retrieve a value using LIFO
// Console.WriteLine(stack.Peek());
// // to detrmine the lenght
// Console.WriteLine(stack.Count);

// foreach (var item in stack)
// {
//    Console.WriteLine(item);
// }

// // Queue FIFO
// Queue queue = new Queue();
// queue.Enqueue("Fundamental");
// queue.Enqueue(123);
// queue.Enqueue("C#");
// queue.Enqueue("Queue");
// queue.Enqueue(90);

// Console.WriteLine(queue.Dequeue());
// Console.WriteLine("Length of queue after dequeue "+queue.Count);
// Console.WriteLine(queue.Peek());
// Console.WriteLine("Length of queue after peek "+queue.Count);

// foreach (var item in queue)
// {
//    Console.Write($"{item}, ");
// }

// Non-Generic Sorted list we can access using index, key ,for loop , foreach loop
SortedList sortedList = new SortedList();
sortedList.Add("Nig","Nigeria");
sortedList.Add("Chn","China");
sortedList.Add("Alg","Algeria");
sortedList.Add("Egt","Egypt");
sortedList.Add("Sou","South Africa");
sortedList.Add("Uk","United Kingdom");
foreach (var item in sortedList)
{
   Console.WriteLine(item);
}
   Console.WriteLine("-------------");

for (var i = 0; i < sortedList.Count; i++)
{
   Console.WriteLine($"{sortedList.GetKey(i)} : {sortedList.GetByIndex(i)}");
}

//Generic type of collections
// generic ArrayList == List
List<string> myStringList = new List<string>()
{
   "Qudus",
   "Bola",
};
myStringList.Add("Mubarak");

// generic HashTable == Dictionary
Dictionary<string,string> myStringDictionary = new Dictionary<string, string>();

//generic sortedList key and value pair
SortedList<int,string> genSortedList = new SortedList<int,string>();

//generic queue
Queue<int> myqueue = new Queue<int>();
// generic stack
Stack<int> genStack = new Stack<int>();

// Disadvantages of non-generic 
//Could lead to runtime error
//takes time to run