namespace Assigment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region . Write a program that prints an identity matrix using for loop, in other words takes a value n from the user and shows the identity table of size n * n.

            //int n = int.Parse(Console.ReadLine());
            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < n; j++)
            //    {
            //        Console.Write(i == j ? 1 : 0);  
            //    }
            //    Console.WriteLine();
            //}

            #endregion

            #region Write a program in C# Sharp to find the sum of all elements of the array.
            //int[] arr = { 1, 2, 4, 4, 7 };
            //int sum = 0;
            //foreach (int i in arr)
            //{
            //    sum += i;
            //}
            //Console.WriteLine(sum);
            #endregion

            #region Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.
            //int[] a1 = { 1, 4, 5, 24, 3, 9 };
            //int[] a2 = { 5, 0, 2, 7, 6, 11 };
            //int[] a3 = new int[a1.Length + a2.Length];
            //Array.Sort(a1);
            //Array.Sort(a2);
            //int i = 0, j = 0;
            //while (i < a1.Length && j < a2.Length)
            //{
            //    if (a1[i] <= a2[j])
            //        a3[i + j] = a1[i++];
            //    else
            //        a3[i + j] = a2[j++];
            //}
            //while (i < a1.Length)
            //    a3[i + j] = a1[i++];
            //while (j < a2.Length)
            //    a3[i + j] = a2[j++];
            //foreach(int x in a3)
            //    Console.Write($"{x} ");
            #endregion

            #region Write a program in C# Sharp to count the frequency of each element of an array.

            //int[] a1 = { 1, 2, 4, 4, 2, 4, 2, 1 };
            //bool[] done = new bool[a1.Length];
            //for (int i = 0; i < a1.Length; i++)
            //{
            //    if (done[i]) continue;
            //    int cnt = 0;
            //    for (int j = 0; j < a1.Length; j++)
            //    {
            //        if (a1[i] == a1[j]) {
            //            cnt++;
            //            done[j] = true;
            //        }

            //    }
            //    Console.WriteLine($"frequency of {a1[i]} is {cnt}");

            //}
            #endregion

            #region Write a program in C# Sharp to find maximum and minimum element in an array

            //int[] a1 = { 4, 6, 8, 2, 4, 2, 5, 7, 3, 6 };
            //int mn = a1[0], mx = a1[0];
            //for (int i = 1; i < a1.Length; i++)
            //{
            //    mn = Math.Min(mn, a1[i]);
            //    mx = Math.Max(mx, a1[i]);
            //}
            //Console.WriteLine($"{mn} , {mx}");

            #endregion

            #region  Write a program in C# Sharp to find the second largest element in an array.

            //int[] a1 = { 4, 6, 8, 2, 4, 2, 5, 7, 3, 6 };
            //int first = 0, second = 0;
            //for (int i = 0; i < a1.Length; i++)
            //{
            //    if (a1[i] >= first)
            //    {
            //        second = first;
            //        first = a1[i];
            //    }
            //    else if (a1[i] > second)
            //        second = a1[i];

            //}
            //Console.WriteLine($"{first} , {second}");
            #endregion


            #region write a program find the longest distance between Two equal cells. 

            //Console.WriteLine("Enter the number of elements");
            //int n = int.Parse(Console.ReadLine());
            //int[] a = new int[n];
            //Console.WriteLine("Enter the array elements");
            //for (int i = 0; i < n; i++)
            //{
            //    a[i] = int.Parse(Console.ReadLine());
            //}

            //int maxDistance = 0;
            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = i + 1; j < n; j++)
            //    {
            //        if (a[i] == a[j])
            //            maxDistance = j - i;
            //    }
            //}
            //Console.WriteLine(maxDistance);

            #endregion

            s
            #region Given a list of space separated words, reverse the order of the words.

            //string word = Console.ReadLine();
            //var arr = word.Split(' ');

            //Array.Reverse(arr);
            //word = "";
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    word += arr[i] + " ";
            //}

            //word = word.TrimEnd();

            //Console.WriteLine(word);
            #endregion

            #region  Write a program to create two multidimensional arrays of same size. Accept value from user and store them in first array

            //int[,] a1 = new int[3, 3];
            //for (int i = 0; i < a1.GetLength(0); i++)
            //{
            //    for (int j = 0; j < a1.GetLength(1); j++)
            //        a1[i, j] = int.Parse(Console.ReadLine());
            //}

            //int[,] a2 = new int[3, 3];
            //for (int i = 0; i < a1.GetLength(0); i++)
            //{
            //    for (int j = 0; j < a1.GetLength(1); j++)
            //        a2[i, j] = a1[i, j];
            //}
            #endregion


            #region  Write a Program to Print One Dimensional Array in Reverse Order

            //int[] a1 = { 4, 6, 8, 2, 4, 2, 5, 7, 3, 6 };

            //for (int i = a1.Length - 1; i >= 0; i--)
            //    Console.WriteLine(a1[i]);
        

            #endregion
        }
    }
}
