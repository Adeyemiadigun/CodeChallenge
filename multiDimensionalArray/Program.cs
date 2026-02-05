//Jagged array is an array of arrays with different length element of jagged array are of reference type.
// int[][] myJaggedArray = new int[4][];

// myJaggedArray[0] = new int[]{1,2,3};
// myJaggedArray[1] = new int[]{2,3,4};
// myJaggedArray[2] = new int[]{3,45,63};
// myJaggedArray[3] = new int[]{1,3,5,7,9,14,20};
// // Console.WriteLine(myJaggedArray[0].Length);
// // Console.WriteLine(myJaggedArray.Length);
// // Console.WriteLine(myJaggedArray[3][6]);
// // myJaggedArray[3][6] = 40;
// // Console.WriteLine(myJaggedArray[3][6]);
// for (int i = 0; i < myJaggedArray.Length; i++)
// {
//   Console.WriteLine("Row{0}", i);
//   for (int j = 0; j < myJaggedArray[i].Length ; j++)
//   {
//     if(j == 0) Console.Write("{");
//     Console.Write($"{myJaggedArray[i][j]},");
//     if(j == myJaggedArray[i].Length-1) Console.Write("}");
//   }
//   Console.WriteLine();
// }

// string[][] myJaggedArray = new string[4][];
// myJaggedArray[0] = new string[]{"adigun","suke","sike"};
// myJaggedArray[1] = new string[]{"group","man","guy"};
// myJaggedArray[2] = new string[]{"good","CLH","hassan","bola"};
// myJaggedArray[3] = new string[]{"one","two","three","four","five","six"};
// for (int i = 0; i < myJaggedArray.Length; i++)
// {
//   Console.WriteLine("Row{0}", i);
//   for (int j = 0; j < myJaggedArray[i].Length ; j++)
//   {
//     if(j == 0) Console.Write("{");
//     Console.Write($"\"{myJaggedArray[i][j]}\",");
//     if(j == myJaggedArray[i].Length-1) Console.Write("}");
//   }
//   Console.WriteLine();
// }

// rectangular 2d array 
// int[,] rectangularArray = new int[3,3]
// {
//     {2,3,4},
//     {5,6,7},
//     {8,9,10}
//  };
//  //Console.WriteLine(rectangularArray.Length);
//  for (int i = 0; i < rectangularArray.GetLength(0); i++)
//  {
//     for (int j = 0; j < rectangularArray.GetLength(1); j++)
//     {
//       Console.Write(rectangularArray[i,j]);
//     }
//     Console.WriteLine();
//  }
 

// int[,] myMultiArray = new int[4,5]
// {
//     {2,3,4,12,43},
//     {5,6,7,34,45},
//     {8,9,10,0,23},
//     {9,11,12,0,12}
//  };
//  for (int i = 0; i < myMultiArray.GetLength(0); i++)
//  {
//     for (int j = 0; j < myMultiArray.GetLength(1); j++)
//     {
//       if (j == 0) Console.Write("{");
//       Console.Write($"{myMultiArray[i,j]},");
//       if (j == myMultiArray.GetLength(1)-1) Console.Write("}");
//     }
//     Console.WriteLine();
//  }

int[][,] myArray = new int[4][,]
{
  new int[,]  { { 0,2,3,4,5},{1,2,3,4,5,}},
  new int[,] {{21,32,1,2,3},{1,2,3,4,2},{1,3,1,7,8}},
  new int[,]  { { 0,2,3,4,5},{1,2,3,4,5,}},
  new int[,] { { 0,2,3,4,5},{1,2,3,4,5,}}

};
for (int i = 0; i < myArray.Length; i++)
{
  Console.WriteLine("Row{0}",i);
  for (int j = 0; j < myArray[i].GetLength(0); j++)
  {
    for (int k = 0; k < myArray[j].GetLength(1); k++)
    {
      if (k == 0) Console.Write("{");
      Console.Write($"{myArray[i][j,k]},");
      if (k == myArray[i].GetLength(1)-1) Console.Write("}");
    }
    Console.WriteLine();
  }
}

