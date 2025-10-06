using System.Reflection;

namespace Week2Practical2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string: ");
            string str = Console.ReadLine();
            Console.WriteLine("enter shift: ");
            int shift = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Number of words entered: {0}",CountWord(str));
            Console.WriteLine("Cipher text: {0}",Encrypt(str,shift));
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

        static string Encrypt(string str,int NOR)
        {
            str.ToCharArray();
            char[] ciphered = new char[str.Length];
            int pointer = 0;
            char temp = ' ';
            foreach(char item in str)
            {
                temp = item;
                if((item >= 65 && item <= 90) || (item >= 97 && item <= 122))
                {
                    ciphered[pointer] = Convert.ToChar(((temp - 65) % 26) + 65);
                }
                else
                {
                    ciphered[pointer] = item;
                }
                    pointer++;
            }
            return string.Concat(ciphered);
        }
    }
}
