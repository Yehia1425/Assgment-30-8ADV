using Assgment_30_8.Example02;
using Assgment_30_8.Example05;
using System;
using System.Collections;
using System.Diagnostics.Metrics;

namespace Assgment_30_8
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Example01
            //int[] Data01 = { 1, 2, 3, 2, 4, 5, 1, 3, 5, 4 };

            //Hashtable frequencyDict = new Hashtable();

            //foreach (int number in Data01)
            //{
            //    if (frequencyDict.ContainsKey(number))
            //    {
            //        frequencyDict[number]= (int)frequencyDict[number] + 1;
            //    }
            //    else
            //    {
            //        frequencyDict[number] = 1;
            //    }
            //}

            //Console.WriteLine("FrequencyDict of elements:");

            //foreach (DictionaryEntry item in frequencyDict)
            //{
            //    Console.WriteLine($"element Key : {item.Key} And Value : {item.Value}");
            //}




            #endregion

            #region Example02
            //Hashtable hashtable = new Hashtable()
            //{
            //    { "One", 1 },
            //    { "Two", 2 },
            //    { "Three", 3 },
            //    { "Four", 4 }

            //};

            //object Keys = GetMaxValue.GetMaxValueMain(hashtable);
            //Console.WriteLine($"Key with highest value = {Keys}, Value = {hashtable[Keys]}");

            #endregion

            #region Example03
            //Hashtable hashtable = new Hashtable()
            //{
            //{ "1", "apple" },
            //{ "2", "banana" },
            //{ "3", "apple" }

            //};
            //Console.Write("Enter target value: ");
            //string targetValue = Console.ReadLine();


            #endregion

            #region Example04
            // I can not answered this question
            #endregion

            #region Example05
            //int[] numbers = { 1, 2, 3, 2, 3, 1 };
            //bool CheckDep = Duplicate.CheckDuplicate(numbers);
            //Console.WriteLine($"Item : {numbers}");
            #endregion

            #region Example06
            //SortedDictionary<int, string> Student = new SortedDictionary<int, string>();
            //Student.Add(1, "Ahmed");
            //Student.Add(11, "Yehia");
            //Student.Add(13, "Mona");

            //Console.WriteLine("All students:");
            //foreach (var student in Student)
            //{
            //    Console.WriteLine($"ID: {student.Key}, Name: {student.Value}");
            //}

            //Console.WriteLine();


            //int idFind = 13;
            //if (Student.TryGetValue(idFind, out string name))
            //{
            //    Console.WriteLine($"Student with ID {idFind}: {name}");
            //}
            //else
            //{
            //    Console.WriteLine($"Student with ID {idFind} not found");
            //}

            //Console.WriteLine();

            //int idRemove = 1;
            //if (Student.Remove(idRemove))
            //{
            //    Console.WriteLine($"Student with ID {idRemove} removed successfully.");
            //}

            //Console.WriteLine();

            //Console.WriteLine("Students after remova:");
            //foreach (var student in Student)
            //{
            //    Console.WriteLine($"ID: {student.Key}, Name: {student.Value}");
            //}

            #endregion

            #region Example07
            //SortedList<int , string> Employee = new SortedList<int , string>();

            //Employee.Add(1, "Ahmed");
            //Employee.Add(11, "Yehia");
            //Employee.Add(13, "Mona");

            //Console.WriteLine("All Employees (Sorted by ID):");
            //foreach (KeyValuePair<int , string> emp in Employee)
            //{
            //    Console.WriteLine($"ID: {emp.Key}, Name: {emp.Value}");
            //}

            //Console.WriteLine();

            //int idFind = 1;
            //if (Employee.ContainsKey(idFind))
            //{
            //    Console.WriteLine($"Employee with ID {idFind}: {Employee[idFind]}");
            //}
            //else
            //{
            //    Console.WriteLine($"Employee with ID {idFind} not found");
            //}

            //Console.WriteLine();

            //int idRemove = 13;
            //if (Employee.ContainsKey(idRemove))
            //{
            //    Employee.Remove(idRemove);
            //    Console.WriteLine($"Employee with ID {idRemove} removed.");
            //}

            //Console.WriteLine();


            //Console.WriteLine("Employees after removal:");
            //foreach (KeyValuePair<int , string> emp in Employee)
            //{
            //    Console.WriteLine($"ID: {emp.Key}, Name: {emp.Value}");
            //}

            #endregion

            #region Example08
            //int N = 8;
            //int[] arr = { 1, 3, 5, 8 };

            //HashSet<int > Arr = new HashSet<int>();
            //bool first = true;

            //for (int i = 1; i <= N; i++)
            //{
            //    if (!Arr.Contains(i))
            //    {
            //        if (!first)
            //        {
            //            Console.Write(", ");
            //        }
            //        Console.Write(i);
            //        first = false;
            //    }
            //}

            #endregion

            #region Example09
            //int[] Data= {1,2,3,4,5,4,2,3,1,8,9,10 };

            //HashSet<int> Numbers = new HashSet<int>(Data);

            //Console.WriteLine("Unique values:");

            //foreach (int item in Numbers)
            //{
            //    Console.Write(item + " ");
            //}
            #endregion

            #region Example10
            //    Hashtable original = new Hashtable()
            //{
            //    {1, "Ahmed"},
            //    {2, "Mona"},
            //    {3, "Yehia"}
            //};
            //    Hashtable Swapped = new Hashtable();

            //    foreach (DictionaryEntry item in original)
            //    {
            //        Swapped[item.Value] = item.Key;

            //    }

            //    Console.WriteLine("Swapped Hashtable:");
            //    foreach (DictionaryEntry entry in Swapped)
            //    {
            //        Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value}");
            //    }


            #endregion

            #region Example11
            //HashSet<int> set1 = new HashSet<int>() { 1, 2, 3, 4 };
            //HashSet<int> set2 = new HashSet<int>() { 3, 4, 5, 6, };

            //HashSet<int> Union = new HashSet<int>(set1);

            //Union.UnionWith(set2);

            //Console.WriteLine("Union of both sets:");
            //foreach (int num in Union)
            //{
            //    Console.Write(num + " ");
            //}
            #endregion

            #region Example12
            //Dictionary<string, int> First = new Dictionary<string, int>()
            //{
            //{"apple", 1},
            //{"animal", 2},
            //{"airport", 3},
            //{"banana", 4}
            //};

            //Console.Write("Enter target char: ");
            //char targetChar = Console.ReadLine()[0];

            //int count = 0;

            //foreach (KeyValuePair<string , int> item in First)
            //{
            //    if (item.Key.StartsWith(targetChar.ToString(), StringComparison.OrdinalIgnoreCase))
            //    {
            //        count++;
            //    }

            //    Console.WriteLine("Count = " + count);
            //}
            #endregion

            #region Example13
            //SortedSet<int> sortedSet = new SortedSet<int>() { 1, 3, 5, 7, 9, 11 };
            //Console.WriteLine("Elements in ascending order:");
            //int target = int.Parse(Console.ReadLine());

            //SortedSet<int> Gearter = new SortedSet<int>();
            //foreach (int num in sortedSet)
            //{
            //    if (num > target)
            //    {
            //        Gearter.Add(num);
            //    }

            //    Console.WriteLine($"Target : {target} , Geater : {Gearter}");
            //}


            #endregion

            #region Example14
        //    SortedList numbers = new SortedList()
        //{
        //    {1, 10},
        //    {2, 15},
        //    {3, 20},
        //    {4, 25},
        //    {5, 30}
        //};

        //    Console.WriteLine("Keys with even values:");

        //    foreach (DictionaryEntry item in numbers)
        //    {
        //        int value = (int)item.Value;

        //        if (value % 2 == 0) 
        //        {
        //            Console.WriteLine(item.Key);
        //        }
        //    }
            #endregion
        }   
    }
}
