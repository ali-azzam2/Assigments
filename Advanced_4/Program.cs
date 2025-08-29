namespace Advanced_4
{

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
            {
                new Book("1" , "Title1", ["ali", "ahmed"], new DateTime(1 ,2 ,3 ), 10m),
                new Book("2" , "Title2", ["salah", "ahmed"], new DateTime(4 , 5 , 6), 10m),
                new Book("3" , "Title3", ["mohamed", "ahmed"], new DateTime(7 , 8 , 9), 10m),
                new Book("4" , "Title4", ["ali", "shaker"], new DateTime(10, 11, 12), 10m),
                new Book("5" , "Title5", ["ayman", "mahmoud"], new DateTime(13, 11, 15), 10m),
            };
            
            LibraryEngine.ProcessBooks(books, delegate (Book B)
            {
                return B.ISBN;
            });

            LibraryEngine.ProcessBooks(books, B => B.PublicationDate.ToString());  
            

        }
    }
}
