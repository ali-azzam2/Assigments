using System.Buffers.Text;
using System.ComponentModel;
using System.Data.Common;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Reflection.Metadata;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assigment6
{
    internal class Program
    {
        static void ChangeByValue(int x)
        {
            x = x * 2;
        }
        static void ChangeByReference(ref int x)
        {
            x = x * 2;
        }
        static void ChangeByValue(int[] arr)
        {
            arr[0] *= 2;
            arr = [1, 3, 4];
        }
        static void ChangeByReference(ref int[] arr)
        {
            arr[0] *= 2;
            arr = [9, 9, 9];
        }

        static void PrintArr(int[] arr)
        {
            foreach (int i in arr) Console.Write($"{i} ");
            Console.WriteLine();
        }

        static void SumandSub(int x, int y, out int sum, out int sub)
        {
            sum = x + y;
            sub = x - y;
        }

        static int SumDigits(int x)
        {
            int sum = 0;
            while (x > 0)
            {
                sum += x % 10;
                x /= 10;
            }
            return sum;
        }

        static bool IsPrime(int x)
        {
            if (x < 2) return false;
            for (int i = 2; i * i <= x; i++)
            {
                if (x % i == 0)
                    return false;
            }
            return true;
        }
        static void MinMax(int[] arr, ref int mn,  ref int mx)
        {
            foreach(int i in arr)
            {
                mn = Math.Min(mn, i);
                mx = Math.Max(mx, i);
            }
             
        }
        
        static int factorial(int x)
        {
            int ret = 1;
            for (int i = 2; i <= x; i++)
                ret *= i;
            return ret;
        }

        static void ReblaceChar(StringBuilder s, int idx, char c)
        {
            s[idx] = c;
        }  
        static void Main(string[] args)
        {
            #region Explain the difference between passing (Value type parameters) by value and by reference then write a suitable c#example.
            // passing by value will create new variables in heab that have the same value
            // by reference will use the same address by alias name, and any change will affect the original variables
            //int x = 5;
            //ChangeByValue(x);
            //Console.WriteLine(x);
            //ChangeByReference(ref x);
            //Console.WriteLine(x);
            #endregion

            #region Explain the difference between passing (Reference type parameters) by value and by reference then write a suitable c#example.
            // passing by value will create new variable in heab and access the same address
            // passing by reference will pass the array in heab // act as an alias name
            //int[] arr = [ 1, 2, 3, 4, 5 ];
            //ChangeByValue(arr);
            //PrintArr(arr);
            //ChangeByReference(ref arr);
            //PrintArr(arr);

            #endregion

            #region 3- Write a c# Function that accept 4 parameters from user and return result of summation and subtracting of two numbers
            //int x = 6, y = 4;
            //SumandSub(x, y, out int sum, out int sub);
            //Console.WriteLine($"{sum} , {sub}");
            #endregion

            #region Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.
            //Console.WriteLine(SumDigits(25));
            #endregion

            #region Create a function named "IsPrime", which receives an integer number and retuns true if it is prime, or false if it is not:
            //Console.WriteLine(IsPrime(13));
            //Console.WriteLine(IsPrime(24));
            #endregion

            #region Create a function named MinMaxArray, to return the minimum and maximum values stored in an array, using reference parameters

            //int[] arr = { 1, 53, 5, 3, 1, 4 };
            //int mn = arr[0], mx = arr[0];
            //MinMax(arr, ref mn, ref mx);
            //Console.WriteLine($"{mn} , {mx}");

            #endregion

            #region Create an iterative (non-recursive) function to calculate the factorial of the number specified as parameter
            //Console.WriteLine(factorial(5));
            #endregion

            #region Create a function named "ChangeChar" to modify a letter in a certain position(0 based) of a string, replacing it with a different letter
            //StringBuilder s = new StringBuilder();
            //s.Append("bli");
            //ReblaceChar(s, 0, 'a');
            //Console.WriteLine(s);

            #endregion

        }

    }
}
