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
            Console.WriteLine("Plain Text: {0}",Decrypt(str,shift));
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
            str = str.ToUpper();
            str.ToCharArray();
            char[] ciphered = new char[str.Length];
            int pointer = 0;
            char temp = ' ';
            foreach(char item in str)
            {
                temp = item;
                if((item >= 65 && item <= 90) || (item >= 97 && item <= 122))
                {
                    temp = Convert.ToChar(item - 65);
                    temp = Convert.ToChar(temp % 26);
                    temp = Convert.ToChar(temp + NOR);
                    temp = Convert.ToChar(temp + 65);
                    ciphered[pointer] = temp;
                }
                else
                {
                    ciphered[pointer] = item;
                }
                    pointer++;
            }
            return string.Concat(ciphered);
        }
        static string Decrypt(string str, int NOR)
        {
            str = str.ToUpper();
            str.ToCharArray();
            char[] Deciphered = new char[str.Length];
            int pointer = 0;
            char temp = ' ';
            foreach (char item in str)
            {
                temp = item;
                if ((item >= 65 && item <= 90) || (item >= 97 && item <= 122))
                {
                    temp = Convert.ToChar(item - 65);
                    temp = Convert.ToChar(temp % 26);
                    temp = Convert.ToChar(temp - NOR);
                    temp = Convert.ToChar(temp + 65);
                    Deciphered[pointer] = temp;
                }
                else
                {
                    Deciphered[pointer] = item;
                }
                pointer++;
            }
            return string.Concat(Deciphered);
        }
    }
}
