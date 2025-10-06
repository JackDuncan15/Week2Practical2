namespace Week2Practical2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string: ");
            string str = Console.ReadLine();
            Console.WriteLine("Number of words entered: {0}",CountWord(str));
        }

        static int CountWord(string str)
        {
            int count = 1;
            str.ToCharArray();
            foreach (char item in str)
            {
                if (item == ' ')
                {
                    count++;
                }
            }
            return count;
        }
    }
}
