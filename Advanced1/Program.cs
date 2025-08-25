
namespace Advanced1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var R1 = new Range<int>(1, 100);
            Console.WriteLine(R1.IsInRange(26));
            Console.WriteLine(R1.IsInRange(140));
            Console.WriteLine(R1.Lenght());
        }
    }
}
