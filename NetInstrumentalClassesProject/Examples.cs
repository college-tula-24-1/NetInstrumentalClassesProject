using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace NetInstrumentalClassesProject
{
    static class Examples
    {
        public static void StringMethosExamples()
        {
            String str1 = "Hello world";
            string str2 = new String('*', 10);

            Console.WriteLine(str1[4]);
            Console.WriteLine(str2.Length);

            for (int i = 0; i < str1.Length; i++)
                Console.Write($"{str1[i]} ");
            Console.WriteLine();

            foreach (char sym in str1)
                Console.Write($"{sym} ");
            Console.WriteLine();

            /*
            ==, !=
            */


            string s1 = "HeLlo";
            string s2 = "Hello";
            string s3 = "ll";
            Console.WriteLine(String.Compare(s1, s2));
            Console.WriteLine(s1.Contains(s3));
            Console.WriteLine(s2.Contains(s3));
            Console.WriteLine(s1 + s2);
            Console.WriteLine(String.Concat(s1, s2));

            Console.WriteLine(s1.StartsWith("H"));
            Console.WriteLine(s1.StartsWith("*"));
            Console.WriteLine(s1.EndsWith("o"));
            Console.WriteLine(s1.EndsWith("*"));

            Console.WriteLine(s1.IndexOf(s3));
            Console.WriteLine(s2.IndexOf(s3));

            Console.WriteLine(s1.Insert(3, "$$$"));

            string[] lines = new string[] { "aaa", "bbb", "ccc", "ddd" };
            string result = String.Join('-', lines);
            Console.WriteLine(result);
            string[] strArray = result.Split('-');
            foreach (string s in strArray)
                Console.WriteLine(s);

            string text = "Строка — это объект типа String значение которого — текст. Внутреннее хранение текста осуществляется в виде последовательной коллекции объектов Char, которые только для чтения. Свойство Length строки представляет количество объектов, содержащихся в Char, а не число символов Юникода. Чтобы получить доступ к отдельным точкам кода Юникода в строке, используйте объект StringInfo.";
            var words = text.Split(new char[] { ' ', '.', ',', '-' });
            foreach (var w in words)
                Console.WriteLine(w);

            string bigStr = "Hello world! Hello people! Hello all!";
            Console.WriteLine(bigStr.Substring(13, 12));


            string title = "*** Hello      ****      JavaScript     **    World";
            string jsResult;

            int indexStart = title.IndexOf(' ');
            indexStart = title.IndexOf(' ', indexStart + 1);
            indexStart = title.IndexOf(' ', indexStart + 1) + 1;
            int indexEnd = title.IndexOf(' ', indexStart + 1);
            jsResult = title.Substring(indexStart, indexEnd - indexStart);
            Console.WriteLine(jsResult);

            string name = "          Bobby     Smith   ";
            Console.WriteLine(name.TrimEnd());

            Console.WriteLine(title.Remove(10, 10));
        }

        public static void StringRegexpExamples()
        {
            string text = "ехал грека через реку видид грека в реке рак, сунул грека руку в реку, рак за руку грека цап";
            Regex regex = new Regex(@"(\w*)рек(\w*)");

            var matches = regex.Matches(text);
            if (matches.Count > 0)
            {
                foreach (Match match in matches)
                    Console.WriteLine(match.Value);
            }
        }

        public static void InterpolationStringBuilderExample()
        {
            int value = 123;
            string str1 = $"Value = {value}";
            string path = @"D:\Folder1\Folder2\file.txt";

            string folder = "Folder3";
            path = @$"D:\Folder1\{folder}";

            int a = 20;
            int b = 30;

            Console.WriteLine($"{a} + {b} = {a + b}");
            Console.WriteLine($"{a:d5} + {b:d5} = {a + b}");

            double x = 2;
            double y = 3;
            Console.WriteLine($"{x} / {y} = {(x / y):f2}");

            string s = "Bobby";
            Console.WriteLine($"*****{s,-10}*****");

            StringBuilder sb = new StringBuilder("Hello");
            sb.Append(" World");
            Console.WriteLine(sb.Length);
            Console.WriteLine(sb.Capacity);
        }
    }
}
