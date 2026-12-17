using System.Text;

namespace _03_HW_CSharp
{
    internal class Program
    {
        static void Task1()
        {
            Console.WriteLine(" ------------------- Task 1 -------------------");

            string str = "Hello";
            Console.WriteLine(str);
            Console.Write("Enter string : ");
            string insertStr = Console.ReadLine();
            Console.Write("Enter position : ");
            int pos = int.Parse(Console.ReadLine()!);
            for (int i = 0; i < str.Length; i++)
            {
                if (pos == i)
                {
                    str = str.Insert(pos, insertStr);
                    break;
                }
            }
            Console.WriteLine(str);
        }

        static void Task2()
        {
            Console.WriteLine(" ------------------- Task 2 -------------------");

            Console.Write("Enter string : ");
            string str = Console.ReadLine();
            string checkStr = "";
            for (int i = str.Length - 1; i >= 0; i--)
            {
                checkStr += str[i];
            }
            Console.WriteLine(str);
            Console.WriteLine(checkStr);

            if (str == checkStr)
                Console.WriteLine("Word is a palindrom");
            else
                Console.WriteLine("Word is not a palindrom");
        }

        static void Task3()
        {
            Console.WriteLine(" ------------------- Task 3 -------------------");

            string str = "Lorem Ipsum Dolor";
            int smallCount = 0;
            int bigCount = 0;
            int totalCount = str.Length;
            foreach (var elem in str)
            {
                if (char.IsLower(elem)) smallCount++;
                if (char.IsUpper(elem)) bigCount++;
            }
            Console.WriteLine($"Procent of small letters : {(double)smallCount / totalCount * 100}%");
            Console.WriteLine($"Procent of upper letters : {(double)bigCount / totalCount * 100}%");
            Console.WriteLine();
        }
        static void Task4()
        {
            Console.WriteLine(" ------------------- Task 4 -------------------");

            string[] words = ["Lorem", "Ipsum", "Dolo", "For"];
            foreach (var item in words)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
            string checkWord;
            for (int i = 0; i < words.Length; i++)
            {
                checkWord = words[i];
                if (checkWord.Length == 5)
                {
                    words[i] = words[i].Substring(0, words[i].Length - 3) + "$$$";
                }
            }
            foreach (var item in words)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
        static void Task5()
        {
            Console.WriteLine(" ------------------- Task 5 -------------------");

            string message = "Lorem ipsum dolor bor regot";
            Console.WriteLine(message);
            string[] words = message.Split(" ");
            Console.Write("Enter word number : ");
            int number = int.Parse(Console.ReadLine()!);
            if (number > 5 || number < 0)
            {
                Console.WriteLine("Number by default now is 0");
                number = 0;
            }
            for (int i = 0; i < words.Length; i++)
            {
                if(i == number-1)
                {
                    Console.WriteLine($"First letter : {words[i][0]}");
                }
            }
            Console.WriteLine();
        }
        static void Task6()
        {
            Console.WriteLine(" ------------------- Task 6 -------------------");

            string words = "       Lorem   ipsum   dolor    good ribofd     ";
            Console.WriteLine($"/{words}/");
            words = words.Trim(new char[] { ' ' });
            string[] splitWords = words.Split(" ",StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < splitWords.Length; i++)
            {
                if (i == splitWords.Length-1)
                    Console.Write(splitWords[i]);
                else
                    Console.Write(splitWords[i] + "*");
            }
            Console.WriteLine();
        }
        static void Task7()
        {
            Console.WriteLine(" ------------------- Task 7 -------------------");

            StringBuilder builder = new();
            string word;
            while (true)
            {
                Console.Write("Enter a word : ");
                word = Console.ReadLine();
                if (word.EndsWith('.'))
                {
                    builder.Append(word);
                    break;
                }
                else
                    builder.Append(word + " ");
            }
            Console.WriteLine(builder);
        }
        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
            Task6();
            Task7();
        }
    }
}
