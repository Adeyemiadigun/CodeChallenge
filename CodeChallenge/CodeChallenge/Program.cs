//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Program
//{
//    static void Main()
//    {
//        List<int> cand = new List<int> { 10, 1, 2, 7, 6, 1, 5 };
//        int targ = 8;
//        cand.Sort();

//        HashSet<string> uniqueCombos = new HashSet<string>();
//        List<int> current = new List<int>();

//        FindCombinations(cand, 0, targ, current, uniqueCombos);

//        Console.WriteLine(uniqueCombos.Count);
//        foreach (var combo in uniqueCombos)
//        {
//            Console.WriteLine(combo);
//        }
//    }

//    static void FindCombinations(List<int> cand, int start, int target, List<int> current, HashSet<string> result)
//    {
//        if (target == 0)
//        {
//            var sortedCombo = current.OrderBy(x => x).ToList();
//            string key = string.Join(",", sortedCombo);
//            result.Add(key);
//            return;
//        }

//        for (int i = start; i < cand.Count; i++)
//        {
//            if (cand[i] > target) continue;
//            current.Add(cand[i]);
//            FindCombinations(cand, i + 1, target - cand[i], current, result);
//            current.RemoveAt(current.Count - 1); // Backtrack
//        }
//    }
//}


//HashSet<string> ts = new HashSet<string>();
//List<int> cand = [10, 1, 2, 7, 6, 1, 5];
//// 1 1 2 5 6 7 10;
//cand.Sort();
//int targ = 8;
//for (int i = 0; i < cand.Count; i++)
//{
//    for (int j = 0; j < cand.Count; j++)
//    {
        
//    }
//}

//Console.WriteLine(ts.Count);
//foreach (var list in ts)
//{
//    foreach (var item in list)
//    {
//        Console.Write(item);
//    }
//    Console.WriteLine();
//}

//var @string = "leetcodeleet";
//var @string2 = "leet";

//if (@string.Contains(@string2))
//{
//    Console.WriteLine(@string.IndexOf(string2[0]));
//}
//else
//{
//    Console.WriteLine("false");
//}

