namespace Assigment3
{

    class Point : IComparable, ICloneable
    {
        public Point()
        {

        }
        public Point(double x)
        {
            X = x;
        }

        public Point(double x, double y) : this(x)
        {
            Y = y;
        }

        public Point(double x, double y, double z) : this(x, y)
        {
            Z = z;
        }

        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public object Clone()
        {
            return new Point
            {
              X = this.X, Y = this.Y, Z = this.Z
            };
        }

        public int CompareTo(object? obj)
        {
            if(obj == null)return X.CompareTo(null);
            var other = obj as Point;
            if(X == other.X)
                return Y.CompareTo(other.Y);
            else
                return X.CompareTo(other.X);
        }

        public override string ToString()
        {
            return $"Point ({X}, {Y}, {Z})";
        }
    }

  

    internal class First
    {
        
        static void Main(string[] args)
        {
            Point p1 = new(1, 2, 3);
            Point p2 = new(1, 2, 3);

            #region is p1 == p2
            if(p1 == p2)
                Console.WriteLine("Equals");
            // it is not equals because it comparison references 
            #endregion

            Point[] arr = new Point[5];
            Random rnd = new Random();
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = new Point();
                arr[i].X = rnd.Next(1, 12);
                arr[i].Y = rnd.Next(1, 12);
                arr[i].Z = rnd.Next(1, 12);
            }

            Array.Sort(arr);
            foreach (Point p in arr) Console.WriteLine(p);
            Console.WriteLine("----------------------------------");
            Point clonable = (Point)p1.Clone();
            Console.WriteLine(clonable);

        }
    }
}
