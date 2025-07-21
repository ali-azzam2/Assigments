using System.Net.Cache;
using System.Reflection;

namespace ConsoleApp1
{
    internal class Program
    {
        enum WeekDays
        {
            Saturday = 1,
            Sunday = 2,
            Monday = 3,
            Tuesday = 4,
            Wednesday = 5,
            Thursday = 6,
            Friday = 7,
        }
        struct Person
        {
          
            public string Name { get; set; }
            public int Age { get; set; }

            public override string ToString()
            {
                return $"{Name}, {Age}";
            }
        }

        [Flags]
        enum Permissions
        {
            Read = 1,
            Write = 2,
            Delete = 4,
            Execute = 8,
        }

        static void AddPermission(ref Permissions permissions ,string proberty)
        {
            if(Enum.TryParse<Permissions>(proberty, true, out Permissions bit)){
                permissions |= bit;
            }
            else
            {
                Console.WriteLine("Not Found Permission");
            }
        }
        static void RemovePermission(ref Permissions permissions, string proberty)
        {
            if (Enum.TryParse<Permissions>(proberty, true, out Permissions bit))
            {
                permissions &= ~bit;
            }
            else
            {
                Console.WriteLine("Not Found Permission");
            }
        }

        enum Colors
        {
            Red,
            Green,
            Blue,
        }

        struct Point
        {
            public double X { get; }
            public double Y { get; }

            public Point(double x, double y)
            {
                X = x;
                Y = y;
            }
        }
        public class HireDate
        {
            public int Day { get; set; }
            public int Month { get; set; }
            public int Year { get; set; }
            public HireDate(int day, int month, int year)
            {
                Day = (day >= 1 && day <= 31) ? day : throw new ArgumentException("Invalid day");
                Month = (month >= 1 && month <= 12) ? month : throw new ArgumentException("Invalid month");
                Year = (year >= 1900 && year <= DateTime.Now.Year) ? year : throw new ArgumentException("Invalid year");
            }

            public override string ToString()
            {
                return $"Date {Day} / {Month} / {Year}";
            }
        }

        [Flags]
        public enum SecurityLevel
        {
            Guest = 1,
            Developer = 2,
            Secretary = 4,
            DBA = 8,
            SecurityOfficer = 14
        }
        public class Employee
        {
            public Employee(int id, string name, char gender, SecurityLevel security, double salary, HireDate hireDate)
            {
                ID = id;
                Name = name;
                Gender = gender;
                SecurityLevel = security;
                Salary = salary;
                HireDate = hireDate;
            }
            public int ID { get; set; }
            public string Name { get; set; }
            public SecurityLevel SecurityLevel { get; set; }
            public double Salary { get; set; }
            public HireDate HireDate { get; set; }
            private char gender;
            public char Gender
            {
                get { return gender; }
                set
                {
                    if (value == 'M' || value == 'F')
                        gender = value;
                }
            }

            public override string ToString()
            {
                return $"{ID} - {Name} - {(Gender == 'M' ? "Male" : "Female")} - {SecurityLevel} - {String.Format("{0:C}", Salary)} - {HireDate}";
            }
        }
            static void Main(string[] args)
        {
            #region Create an enum called "WeekDays" with the days of the week (Monday to Sunday) as its members. Then, write a C# program that prints out all the days of the week using this enum.

            //for(int i = 1; i <= 7; i++)
            //    Console.WriteLine((WeekDays)i);

            #endregion

            #region Define a struct "Person" with properties "Name" and "Age". Create an array of three "Person" objects and populate it with data. Then, write a C# program to display the details of all the persons in the array.

            //Person[] persons = new Person[3];
            //persons[0] = new Person { Name = "ALi", Age = 3 };
            //persons[1] = new Person { Name = "ALi", Age = 3 };
            //persons[2] = new Person { Name = "ALi", Age = 3 };
            //foreach(Person p in persons)
            //    Console.WriteLine($"{p.Name}, {p.Age}");


            #endregion

            #region Assign the following Permissions (Read, write, Delete, Execute) in a form of Enum. Create Variable from 
            //previous Enum to Add and Remove Permission from variable, check if specific Permission is existed inside variable


            //Permissions permissions = new Permissions();
            //AddPermission(ref permissions, "Read");
            //AddPermission(ref permissions, "write");
            //Console.WriteLine(permissions);
            //RemovePermission(ref permissions, "Read");
            //Console.WriteLine(permissions);
            #endregion

            #region Create an enum called "Colors" with the basic colors (Red, Green, Blue) as its members.
            //Write a C# program that takes a color name as input from the user and displays a message indicating whether the input color is a primary color or not.

            //string input = Console.ReadLine();
            //Console.WriteLine((Enum.TryParse<Colors>(input, true, out _) ? "Primary Color" : "Not Primary Color"));




            #endregion

            #region Create a struct called "Point" to represent a 2D point with properties "X" and "Y".
            //Write a C# program that takes two points as input from the user and calculates the distance between them.

            //double x1 = double.Parse(Console.ReadLine());
            //double y1 = double.Parse(Console.ReadLine());
            //Point a = new Point(x1, y1);

            //double x2 = double.Parse(Console.ReadLine()!.Trim());
            //double y2 = double.Parse(Console.ReadLine()!.Trim());
            //Point b = new Point(x2, y2);

            //double x = b.X - a.X;
            //double y = b.Y - a.Y;
            //double distance = Math.Sqrt(x * x + y * y);

            #endregion

            #region Create a struct called "Person" with properties "Name" and "Age". Write a C# program that takes details of 3 persons as input from the user and displays the name and age of the oldest person.

            //int cnt = 3;
            //Person[] persons = new Person[cnt];

            //int idx = -1, mx = 0;
            //for (int i = 0; i < cnt; i++)
            //{
            //    persons[i].Name = Console.ReadLine();
            //    persons[i].Age = int.Parse(Console.ReadLine());
            //    if (persons[i].Age > mx)
            //    {
            //        mx = persons[i].Age;
            //        idx = i;
            //    }
            //}
            //Console.WriteLine(persons[idx]);
            #endregion


            #region Create an array of Employees with size three a DBA, Guest and the third one is security officer who have full permissions. (Employee [] EmpArr;)

            //Employee[] Employees = new Employee[3];

            //Employees[0] = new Employee(1, "Ayman", 'M', SecurityLevel.DBA, 150000, new HireDate(5, 3, 2018));
            //Employees[1] = new Employee(2, "Nora", 'F', SecurityLevel.Guest, 40000, new HireDate(10, 6, 2021));
            //Employees[2] = new Employee(3, "Omar", 'M', SecurityLevel.SecurityOfficer, 180000, new HireDate(20, 11, 2015));
            //foreach (Employee emp in Employees)
            //    Console.WriteLine(emp);
            #endregion
        }
    }
}
