//Number 1
/* 
The initial capacity of a list is set to 0 when it is created without specifying a capacity.However, as elements are been added the capacity increases.

Capacity is the number of element a list can currently hold without resizing.
*/

//Number 2

// Initially after adding 10 elements to the list the capacity is 10 but after adding 5 more elements to the list the capacity increases to the next power of 2 greater than the initial capacity which will be 20, the resizimg is done to avoid frequent memory allocations and copying and for the purpose of potential adding of elements.

// List<int> capacity = new List<int>{2,3,4,5,5,12,2,4,5,9};

// Console.WriteLine(capacity.Capacity);//10

// capacity.AddRange([1,2,3,4,5]);

// Console.WriteLine(capacity.Capacity);//20

//Number 3
/* 
Insert Operation 
if a value is inserted at the begining of the list, it takes the first index and the element which previously occupies the first index is shifted to the second index.
 */

// List<int> ints = new List<int> { 2, 3, 4, 5, 5, 12, 2, 4, 5, 9 };

// ints.Insert(0,21);// Inserting in the first index.

//Number 4
// Remove Operation
/* 
  initially the list contains 20 elements but after removing the first occurence of a specified element the eleemnts in the list reduces to 19
*/

// List<int> ints = new List<int> { 2, 3, 4, 5, 5, 12, 2, 4, 5, 9 };//contains 10 elements

// ints.Remove(2);

// Console.WriteLine(ints.Count);//contains 9 elements after removal operation


//Number 5
//IndexOf Operation
/* 
IndexOf specifies the index which an element occupies
*/

// List<int> ints = new List<int> { 2, 3, 4, 5, 5, 12, 2, 4, 5, 9 };//contains 10 elements

// Console.WriteLine(ints.IndexOf(5));// Prints 3 which indicates the index of the first occurrence of 5

//Number 6

//Contains Operation
// Constains method return true if the element ispresent in the lsit and false if it is not present
// List<int> ints = new List<int> { 2, 3, 4, 5, 5, 12, 2, 4, 5, 9 };//contains 10 elements

// Console.WriteLine(ints.Contains(5));

// Number 7
// Count Property
// If a list contains 40 element amd another 10 elemets are added to the list , the value of the count property will be 50 because it counts the number of elements int the list 

// List<int> ints = new List<int>{2,3,4,5,5,12,2,4,5,9};

// Console.WriteLine(ints.Count);//10

// ints.AddRange([1,2,3,4,5]);
// Console.WriteLine(ints.Count);//prints 15

// Number 8

// The ToArray method copies the element in a list into an array and the number of elements in the list is the length of the array
//if a list contains 50 elements the length of the array returned will be 50.

// List<int> ints = new List<int>{2,3,4,5,5,12,2,4,5,9};

// int[] newArray = ints.ToArray(); //copies the elemets in the list into an array

// Console.WriteLine(newArray.Length); //prints the length of the array which is 10


// Number 9

// RemoveAt Operation 
// If a list contains 60 Elements the index of the last element in the list is 59 so after removing after removing an element from the list the index of the last element is 58.

// List<int> ints = new List<int>{2,3,4,5,5,12,2,4,5,9};

// ints.RemoveAt(2);// remove the element at index 2
// Console.WriteLine(ints.IndexOf(9));//returns 8

//Number 10
// The clear() method clears all the element in a list so the count property will return 0

// List<int> ints = new List<int>{2,3,4,5,5,12,2,4,5,9};

// ints.Clear();// Clears all the elements in the list

// Console.WriteLine(ints.Count);//returns 0