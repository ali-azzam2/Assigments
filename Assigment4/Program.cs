using System.Text;

namespace Assigment4
{

    public interface IShape
    {
        public double Area { get;}

        void DisplayShapeInfo();

    }

    public interface ICircle : IShape
    {
        public double radius { get; set; }
    }
    public interface IRectangle : IShape
    {
        public double Lenght { get; set; }
        public double Height { get; set; }

    }

    public class Circle : ICircle
    {
        public double radius { get ; set ; }
        public double Area
        {
            get => radius * radius * Math.PI;
        }


        public void DisplayShapeInfo()
        {
            Console.WriteLine($"The raduis is {radius} and the area is {Area}");
        }
    }

    public class Rectangle : IRectangle
    {
        public double Lenght { get; set; }
        public double Height { get; set; }

        public double Area => Lenght * Height;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"The hieght is {Height}, the Lenght is {Lenght} and the area is {Area}");
        }
    }

    
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1
            #region 1) What is the primary purpose of an interface in C#?
            // b) To define a blueprint for a class
            #endregion

            #region Question 2:Which of the following is NOT a valid access modifier for interface members in C#?

            // protected
            #endregion

            #region Question 3: Can an interface contain fields in C#?

            //No
            #endregion

            #region Question 4: In C#, can an interface inherit from another interface?

            //b) Yes, interfaces can inherit from multiple interfaces

            #endregion

            #region Question 5: Which keyword is used to implement an interface in a class in C#?

            // NONE
            #endregion

            #region Question 6: Can an interface contain static methods in C#?

            //Yes
            #endregion

            #region Question 7: In C#, can an interface have explicit access modifiers for its members?
            //b) No, all members are implicitly public

            #endregion

            #region Question 8: What is the purpose of an explicit interface implementation in C#?

            //b) To provide a clear separation between interface and class members

            #endregion

            #region Question 9: In C#, can an interface have a constructor?
            //b) No, interfaces cannot have constructors

            #endregion

            #region Question 10: How can a C# class implement multiple interfaces?
            //c) By separating interface names with commas


            #endregion
            #endregion

            #region Part 02
            #region Question 01
            IShape circle = new Circle() { radius = 14 };
            IShape rect = new Rectangle() { Height = 5, Lenght = 7 };
            circle.DisplayShapeInfo();
            rect.DisplayShapeInfo();  
            #endregion
            
            #endregion


        }
    }
}
