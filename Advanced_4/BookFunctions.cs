using System.Text;

namespace Advanced_4
{
    public class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.Title;
        }

        public static string GetAuthors(Book B)
        {
            StringBuilder str = new StringBuilder("Authors : \n");
            foreach(var author in B.Authors)
                str.Append($"{str}, ");
            str.Remove(str.Length - 2, 2);
            return str.ToString();
        }

        public static string GetPrice(Book B)
        {
            return B.Price.ToString();
        }
    }
}
