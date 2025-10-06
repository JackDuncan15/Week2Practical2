using System.ComponentModel;
using System.Reflection;

namespace Week2Practical2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice = 0;
            string str = "";
            do
            {
                Menu();
                if (choice == 1)
                {
                    Console.WriteLine("Enter a string: ");
                    str = Console.ReadLine();
                    Console.WriteLine("Number of words entered: {0}", CountWord(str));
                }
                else if (choice == 2)
                {
                    Console.WriteLine("Enter a string: ");
                    str = Console.ReadLine();
                    Console.WriteLine("enter shift: ");
                    int shift = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Cipher text: {0}", Encrypt(str, shift));
                }
                else if (choice == 3)
                {
                    Console.WriteLine("enter shift: ");
                    int shift = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Cipher text: {0}", Decrypt(str, shift));
                }
                else { choice = 0; }
            } while (choice != 0);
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
        static void Menu()
        {
            Console.WriteLine("1.Count Words");
            Console.WriteLine("2.Encrypt");
            Console.WriteLine("3.Decrypt");
            Console.WriteLine("0.Exit");
        }
    }
}
