namespace Advanced_3
{
    internal class Program
    {
        static void Reverse<T>(ref Queue<T> q)
        {
            if (q is null) return;
            Stack<T> stack = new Stack<T>();
            while (q.Count > 0)
                stack.Push(q.Dequeue());

            while (stack.Count > 0)
                q.Enqueue(stack.Pop());
        }

        static char ReverseChar(char c)
        {
            if(c == ')')return '(';
            if(c == '}')return '{';
            if (c == ']') return '[';
            return '#';
        }

        static bool Balanced(string s)
        {
            if(s == null) return false;
            Stack<char>stack = new Stack<char>();
            for (int i = 0; i < s.Length; i++)
            {
                if(stack.Count == 0 || stack.Peek() != ReverseChar(s[i]))
                {
                    stack.Push(s[i]);
                }
                else
                {
                    stack.Pop();
                }
            }
            return stack.Count == 0;
        }
        static void Main(string[] args)
        {
            #region Reverse
            //Queue<int> q = new Queue<int>([1, 2, 3, 4, 5, 6]);
            //foreach (int i in q) Console.Write($"{i} ");
            //Console.WriteLine("\n-------- Reverese ---------");
            //Reverse(ref q);
            //foreach (int i in q) Console.Write($"{i} "); 
            #endregion

            #region Balanced
            //string a = "{[()]}";
            //string b = "[]{{]}";
            //Console.WriteLine(Balanced(a));
            //Console.WriteLine(Balanced(b)); 
            #endregion

        }
    }
}
