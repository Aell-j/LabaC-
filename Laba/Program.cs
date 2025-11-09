using System;

namespace Laba
{
    public class Programm
    {
        //Task 1
        static double mean(double a, double b)
        {
            return (a + b) / 2;
        }

        //Task 2
        static int sumArray(int[] arr)
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            return sum;
        }

        //Task 3
        static int[] evenNum(int[] arr)
        {
            int even = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    even++;
                }
            }

            int[] array = new int[even];
            int index = 0;
            for (int j = 0; j < arr.Length; j++)
            {
                if (arr[j] % 2 == 0)
                {
                    array[index++] = arr[j];
                }
            }
            return array;
        }

        //Task 5

        public struct Book {
            public string Title;
            public string Author;
            public int Year;

            public Book(string title, string author, int year)
            {
                Title = title;
                Author = author;
                Year = year;
            }
        }

        public static void Main()
        {
            //Task 1
            double a, b;
            Console.Write("Введите первое число: ");
            a = Convert.ToInt16(Console.ReadLine());
            Console.Write("\nВведите второе число: ");
            b = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine($"Среднее арифметическое значений: {mean(a, b)} ");

            //Task 2
            int[] array = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine($"\nСумма всех чисел в массиве: {sumArray(array)}");

            //Task 3
            int[] randomArr = { 1, 4, 56, 3, 89, 2, 5, 34 };

            int[] even = evenNum(randomArr);
            Console.Write("\nЧетные элементы:");

            for (int i = 0; i < even.Length; i++)
            {
                Console.Write(even[i] + " ");
            }
            Console.WriteLine($"\nКоличество четных чисел: {even.Length}");

            //Task 4
            List<string> list = new List<string>();
            Console.WriteLine("Enter words (для остановки введите 'stop'): ");

            string stopList = "stop";

            while (true)
            {
                string userWord = Console.ReadLine();
                if (userWord != stopList)
                {
                    list.Add(userWord);
                }
                else
                {
                    break;
                }
            }
            Console.WriteLine("Вы ввели: ");
            foreach (string word in list)
            {
                Console.WriteLine(word);
            }

            //Task 5
            Book[] books = new Book[]
            {
                new Book ("Война и Мир",  "Толстой", 1868 ),
                new Book ("Мастер и Маргарита", "Булгаков", 1967),
                new Book ("Маленький принц", "Экзюпери", 1943)
            };

            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("     НАЗВАНИЕ        АВТОР           ГОД      ");
            Console.WriteLine("----------------------------------------------");

            foreach (Book bo in books) 
            {
                Console.WriteLine(" {0,-18} {1, -15} {2,4}", bo.Title, bo.Author, bo.Year);
            }
            Console.WriteLine("----------------------------------------------");
        }
    }
}