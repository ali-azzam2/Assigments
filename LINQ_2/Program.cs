using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;
using System.Runtime.Intrinsics.X86;
using static LINQ_2.ListGenerators;
using System.Diagnostics.CodeAnalysis;
namespace LINQ_2
{
    class Anagram : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null)return false;
            if (y is null)return false;
            var a = x.ToCharArray();
            Array.Sort(a);
            var b = y.ToCharArray();
            Array.Sort(b);

            return a.SequenceEqual(b);
        }

        public int GetHashCode([DisallowNull] string x)
        {
            var a = x.ToCharArray();
            Array.Sort(a);
            x = a.ToString()!;
            return x.GetHashCode();
        }
    }
    internal class Program
    {
        static string path = "dictionary_english.txt";
        static string[] Words = File.ReadAllLines(path);
        static void Main(string[] args)
        {
            #region Element Operators

            #region 1. Get first Product out of Stock
            //var Result = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            #endregion

            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var Result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            #endregion

            #region 3. Retrieve the second number greater than 5 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var Result = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();

            #endregion

            //Console.WriteLine(Result);

            #endregion

            #region Aggregate Operations

            #region 1. Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int count = Arr.Count(x => x % 2 == 1);

            #endregion

            #region 2. Return a list of customers and how many orders each has.

            //var Result = CustomerList.Select(c => new { Customer = c, NumberOfOrders = c.Orders.Count(o => o is not null) });

            //foreach(var Customer in Result) 
            //    Console.WriteLine(Customer);
            #endregion

            #region 3. Return a list of categories and how many products each has

            //var Result = ProductList.GroupBy(p => p.Category).Select(p => ( p.Key, p.Count() ));

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 4. Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //int sum = Arr.Sum();
            //Console.WriteLine(sum);

            #endregion

            #region 5. Get the total number of characters of all words in dictionary_english.txt

            //int total = Words.Sum(x => x.Length);
            //Console.WriteLine(total);

            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt

            //int lenght = Words.Min(x => x.Length);
            //Console.WriteLine(lenght);

            #endregion

            #region 7. Get the length of the longest word in dictionary_english.txt
            //int lenght = Words.Max(x => x.Length);
            //Console.WriteLine(lenght);

            #endregion

            #region 8. Get the average length of the words in dictionary_english.txt

            //var avg = Words.Average(x => x.Length);
            //Console.WriteLine(avg);

            #endregion

            #region 9. Get the total units in stock for each product category.

            //var Result = ProductList.GroupBy(p => p.Category).Select(p => (p.Key, p.Sum(x => x.UnitsInStock)));

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 10. Get the cheapest price among each category's products

            //var Result = ProductList.GroupBy(p => p.Category).Select(p => (p.Key, p.Min(x => x.UnitPrice)));

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 11. Get the products with the cheapest price in each category (Use Let)

            //var Result = from p in ProductList
            //             group p by p.Category into g
            //             let Min = g.Min(x => x.UnitPrice)
            //             select new { Category = g.Key, Min };

            //foreach (var item in Result) 
            //    Console.WriteLine(item);


            #endregion


            #region 12. Get the most expensive price among each category's products.

            //var Result = ProductList.GroupBy(p => p.Category).Select(p => (p.Key, p.Max(x => x.UnitPrice)));

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 13. Get the products with the most expensive price in each category

            //var Products = ProductList.GroupBy(p => p.Category).SelectMany(             
            //    g => g.Where(p => p.UnitPrice == g.Max(y => y.UnitPrice)));

            // better performence
            //var Products = ProductList.GroupBy(p => p.Category).SelectMany(g => {
            //    var mxPrice = g.Max(y => y.UnitPrice);
            //    return g.Where(p => p.UnitPrice == mxPrice);
            //}
            //);

            //foreach (var item in Products)
            //    Console.WriteLine(item);

            #endregion

            #region 14. Get the average price of each category's products.

            //var Result = ProductList.GroupBy(p => p.Category).Select(g => (g.Key, g.Average(p => p.UnitPrice)));

            //foreach (var item in Result)
            //    Console.WriteLine(item);

            #endregion

            #endregion

            #region Set Operators

            #region 1. Find the unique Category names from Product List
            //var Result = ProductList.Select(p => p.Category).Distinct();
            //foreach (var item in Result)
            //    Console.WriteLine(item); 
            #endregion

            #region 2. Produce a Sequence containing the unique first letter from both product and customer names.

            //var Result = ProductList.Select(x => x.ProductName[0]);
            //var Result2 = CustomerList.Select(x => x.CustomerName[0]);
            //Result = Result.Union(Result2);

            //foreach (var item in Result)
            //    Console.WriteLine(item);
            #endregion

            #region 3. Create one sequence that contains the common first letter from both product and customer names.
            //var Result = ProductList.Select(x => x.ProductName[0]);
            //var Result2 = CustomerList.Select(x => x.CustomerName[0]);
            //Result = Result.Concat(Result2);

            //foreach (var item in Result)
            //    Console.WriteLine(item);
            #endregion

            #region 4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            //var Result = ProductList.Select(x => x.ProductName[0]);
            //var Result2 = CustomerList.Select(x => x.CustomerName[0]);
            //Result = Result.Except(Result2);

            //foreach (var item in Result)
            //    Console.WriteLine(item);

            #endregion

            #region 5. Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates

            //var Result = ProductList.Select(x => x.ProductName.Substring(x.ProductName.Length - 3));
            //var Result2 = CustomerList.Select(x => x.CustomerName.Substring(x.CustomerName.Length - 3));
            //Result = Result.Concat(Result2);

            //foreach (var item in Result)
            //    Console.WriteLine(item);

            #endregion




            #endregion

            #region Quantifiers

            #region 1. Determine if any of the words in dictionary_english.txt contain the substring 'ei'.

            //bool have = Words.Any(x => x.Contains("ei"));
            //Console.WriteLine(have);

            #endregion

            #region 2. Return a grouped a list of products only for categories that have at least one product that is out of stock.

            //var Result = ProductList.GroupBy(p => p.Category).Where(c => c.Any(p => p.UnitsInStock == 0));
            //foreach (var group in Result)
            //{
            //    Console.WriteLine($"---------- {group.Key} -----------");
            //    foreach (var unit in group)
            //        Console.WriteLine(unit);
            //}

            #endregion

            #region 3. Return a grouped a list of products only for categories that have all of their products in stock.
            //var Result = ProductList.GroupBy(p => p.Category).Where(c => c.All(p => p.UnitsInStock > 0));
            //foreach (var group in Result)
            //{
            //    Console.WriteLine($"---------- {group.Key} -----------");
            //    foreach (var unit in group)
            //        Console.WriteLine(unit);
            //}

            #endregion

            #endregion


            #region Grouping Operators

            #region Use group by to partition a list of numbers by their remainder when divided by 5
            //List<int> numbers = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var Result = numbers.GroupBy(x => x % 5);
            //foreach (var group in Result)
            //{
            //    Console.WriteLine($"------------ {group.Key} ---------------");
            //    foreach (var item in group) 
            //         Console.WriteLine(item); 
            //}

            #endregion

            #region Uses group by to partition a list of words by their first letter. Use dictionary_english.txt for Input

            //var Result = Words.GroupBy(s => s[0]);

            //foreach (var group in Result)
            //{
            //    Console.WriteLine($"------------ {group.Key} ---------------");
            //    foreach (var item in group)
            //        Console.WriteLine(item);
            //}
            #endregion

            #region Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            //string[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            //var Result = Arr.GroupBy(x => x, new Anagram());

            //foreach (var group in Result)
            //{
            //    Console.WriteLine($"------------ {group.Key} ---------------");
            //    foreach (var item in group)
            //        Console.WriteLine(item);
            //}

            #endregion

            #endregion
        }
    }
}
