using System.Runtime.CompilerServices;
using System.Threading;
using static LINQ_1.ListGenerators;
namespace LINQ_1
{

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ordering Operators

            #region 1. Sort a list of products by name

            //var Result = ProductList.OrderBy(p => p.ProductName);

            #endregion

            #region 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var Result = Arr.OrderBy(x => x, StringComparer.OrdinalIgnoreCase);
            #endregion

            #region 3. Sort a list of products by units in stock from highest to lowest.
            //var Result = ProductList.OrderByDescending(p => p.UnitsInStock);
            #endregion

            #region 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var Result = Arr.OrderBy(s => s.Length).ThenBy(s => s);

            #endregion

            #region 5. Sort first by-word length and then by a case-insensitive sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var Result = Arr.OrderBy(s => s.Length).ThenBy(s => s, StringComparer.OrdinalIgnoreCase);
            #endregion

            #region 6. Sort a list of products, first by category, and then by unit price, from highest to lowest.

            //var Result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            #endregion

            #region 7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var Result = Arr.OrderBy(f => f.Length).ThenByDescending(f => f, StringComparer.OrdinalIgnoreCase);
            #endregion

            #region 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var Result = Arr.Where(x => x[1] == 'i').Reverse();

            #endregion


            //foreach (var item in Result)
            //    Console.WriteLine(item);

            #endregion

            #region Transformation Operators

            #region 1. Return a sequence of just the names of a list of products.

            //var Result = ProductList.Select(s => s.ProductName);

            #endregion

            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var Result = words.Select(w => new {Lower = w.ToLower(), Upper = w.ToUpper()});

            #endregion

            #region 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.

            // var Result = ProductList.Select(p => new { p.ProductName, p.UnitsInStock, Price = p.UnitPrice });

            #endregion

            #region 4. Determine if the value of int in an array matches their position in the array.

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var Result = Arr.Select((n , i) => n == i ? $"{n} : true" : $"{n} : false");

            #endregion

            #region 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var Result = numbersA.SelectMany(_ => numbersB, (a, b) => (a, b)).Where(p => p.a < p.b)
            //    .Select(p => $"{p.a} is less than {p.b}"); ;

            #endregion

            #region 6. Select all orders where the order total is less than 500.00.

            //var Result = CustomerList.SelectMany(c => c.Orders).Where(o => o.Total < 500);

            #endregion

            #region 7. Select all orders where the order was made in 1998 or later.
            //var Result = CustomerList.SelectMany(c => c.Orders).Where(o => o.OrderDate >= new DateTime(1998, 1, 1));

            #endregion

            //foreach (var item in Result)
            //    Console.WriteLine(item);
            #endregion
        }
    }
}
