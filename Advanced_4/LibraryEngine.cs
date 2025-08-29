namespace Advanced_4
{
    public class LibraryEngine
    {
        public delegate string MyDelegate(Book B);
        public static void ProcessBooks(List<Book> bList,
                                         /*MyDelegate*/ Func<Book,string> fPtr)
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fPtr(B));
            }
        }
    }
}
