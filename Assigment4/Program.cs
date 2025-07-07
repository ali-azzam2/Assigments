namespace Assigment4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 6- Write a program that allows the user to insert an integer then print all numbers between 1 to that number.

            // int r = int.Parse(Console.ReadLine());
            //for (int l = 1; l <= r; l++)
            //{
            //    Console.WriteLine(l);
            //}

            #endregion

            #region Write a program that allows the user to insert an integer then print a multiplication table up to 12.
            //int r = int.Parse(Console.ReadLine());
            //for (int l = 1; l <= 12; l++)
            //{
            //    Console.WriteLine(r * l);
            //}


            #endregion


            #region Write a program that allows to user to insert number then print all even numbers between 1 to this number
            //int x = int.Parse(Console.ReadLine());
            //for (int i = 2; i <= x; i += 2)
            //    Console.WriteLine(i);

            #endregion


            #region Write a program that takes two integers then prints the power.
            //int x = int.Parse(Console.ReadLine());
            //int y = int.Parse(Console.ReadLine());
            //int ans = 1;
            //for (int i = 1; i <= y; i++)
            //    ans *= x;
            //Console.WriteLine(ans);

            #endregion


            #region Write a program to enter marks of five subjects and calculate total, average and percentage.

            //int total = 0;
            //double average = 0;
            //for (int i = 0; i < 5; i++)
            //{
            //    int d = int.Parse(Console.ReadLine());
            //    total += d;
            //    average += d;
            //}
            //average /= 5;

            //Console.WriteLine($"total is {total}, and the average is {average}");

            #endregion


            #region  Write a program to input the month number and print the number of days in that month.

            //int[] monthes = new int[13]{ 0, 31, 28, 31, 30, 31, 30, 31, 30, 31, 30, 31, 30};
            //int month = int.Parse(Console.ReadLine());

            //Console.WriteLine(monthes[month]);

            #endregion

            #region  Write a program to allow the user to enter a string and print the REVERSE of it.

            //string s = Console.ReadLine();
            //for (int i = s.Length - 1; i >= 0; i--)
            //{
            //    Console.Write(s[i]);
            //}

            #endregion

            #region  Write a program to allow the user to enter int and print the REVERSED of it.

            //int x = int.Parse(Console.ReadLine());
            //int rev = 0;
            //while(x > 0)
            //{
            //    int b = x % 10;
            //    rev = rev * 10 + b;
            //    x /= 10;
            //}
            //Console.WriteLine(rev);

            #endregion


            #region  Write a program in C# Sharp to find prime numbers within a range of numbers.

            //int range = int.Parse(Console.ReadLine());
            //for (int i = 2; i <= range; i++)
            //{
            //    bool isPrime = true;
            //    for (int j = 2; j * j <= i; j++)
            //    {
            //        if (i % j == 0)
            //            isPrime = false;
            //    }
            //    if(isPrime)
            //        Console.WriteLine(i);
            //}


            #endregion

            #region  Create a program that asks the user to input three points (x1, y1), (x2, y2), and (x3, y3), and determines whether these points lie on a single straight line.
            //double[] X = new double[3];
            //double[] Y = new double[3];
            //for (int i = 0; i < 3; i++)
            //{
            //    X[i] = int.Parse(Console.ReadLine());
            //    Y[i] = int.Parse(Console.ReadLine());
            //}

            //double slope1 = (Y[1] - Y[0]) / (X[1] - X[0]);
            //double slope2 = (Y[2] - Y[1]) / (X[2] - X[1]);

            //if (slope1 == slope2)
            //    Console.WriteLine("Line");
            //else
            //    Console.WriteLine("Not line");
            #endregion

            #region Last question
            //int numberOfWorkers = int.Parse(Console.ReadLine());
            //for (int i = 0; i < numberOfWorkers; i++)
            //{
            //    int hours = int.Parse(Console.ReadLine());
            //    string result = hours switch
            //    {
            //        >= 2 and <= 3 => "Highly efficient",
            //        > 3 and <= 4 => "needs to improve speed.",
            //        > 4 and <= 5 => "training to improve speed.",
            //        > 5 => "Leave company",
            //        _ => "Must at least 2 hours"
            //    };
            //    Console.WriteLine(result);

            //}

            #endregion
        }
    }
}
