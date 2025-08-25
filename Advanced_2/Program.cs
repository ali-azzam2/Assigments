using System.Collections;
using System.Drawing;

namespace Advanced_2
{

    internal class Program
    {
        static bool Palindrome(List<int> list)
        {

            bool ret = true;
            if (list is not null) {
                for (int i = 0, j = list.Count - 1; i < j && ret; i++, j--)
                {
                    ret &= list[i] == list[j];
                }
            }
            return ret;
        }

        static void Duplicates(ref int[] arr)
        {
            if (arr is null) return;
            List<int> list = new List<int>();
            
            for (int i = 0; i < arr.Length; i++)
            {
                bool seen = false;
                for (int j = 0; j < i; j++) 
                    if (arr[i] == arr[j])
                    {
                        seen = true;
                        break;
                    }
                if(!seen)
                    list.Add(arr[i]);
            }

            arr = list.ToArray<int>();
        }

        static void RemoveOdd(ref ArrayList list)
        {
            if (list is null) return;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                int x = (int?)list[i] ?? 0;
                if ((x & 1) == 1)
                {
                    list.RemoveAt(i);
                }
            }
        }
        static void Main(string[] args)
        {
            #region Reverse ArrayList
            //var arrayList = new ArrayList(new int[1, 2, 3, 4, 7, 5]);
            //for (int i = 0, j = arrayList.Count - 1; i < j; i++, j--)
            //{
            //    object? tmp = arrayList[i];
            //    arrayList[i] = arrayList[j];
            //    arrayList[j] = tmp;
            //}

            #endregion

            #region Even List
            //List<int> list = new List<int>([1, 2, 3, 4, 5]);

            //var even = list.FindAll(x => x % 2 == 0);
            //foreach (var x in even) Console.WriteLine(x); 
            #endregion

            #region FixedSizeList<T>

            //FixedSizeList<int> list = new FixedSizeList<int>(2);
            //list.Add(1);
            //list.Add(2);
            //Console.WriteLine("Full");
            //list.Add(3);

            #endregion

            #region Numbers greater than me

            //string input = Console.ReadLine()!; // size int queries
            //var arr = input.Split(' ');
            //int n = int.Parse(arr[0]); 
            //int q = int.Parse(arr[1]); 

            //input = Console.ReadLine()!;
            //List<int> list = new List<int>(n);
            //foreach (var item in input.Split(' '))
            //    list.Add(int.Parse(item));

            //while(q-- > 0)
            //{
            //    int x = int.Parse(Console.ReadLine()!);
            //    Console.WriteLine(list.Count(num => num > x));
            //}



            #endregion

            #region Palindrome
            //var list = new List<int>([1, 2, 3, 4, 5]);
            //var list2 = new List<int>([5, 4, 3, 4, 5]);
            //Console.WriteLine(Palindrome(list));
            //Console.WriteLine(Palindrome(list2));
            #endregion

            #region Duplicates

            //int[] arr = [1, 2, 4, 3, 1, 4, 2, 5, 4, 3, 2, 4];
            //Duplicates(ref arr);
            //foreach (int i in arr) Console.Write($"{i} ");

            #endregion

            #region Remove Odd Numbers
            //var arrayList = new ArrayList(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 });
            //RemoveOdd(ref arrayList);
            //foreach (int i in arrayList) Console.Write($"{i} "); 
            #endregion
        }
    }
}
