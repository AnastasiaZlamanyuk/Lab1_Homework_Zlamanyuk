using System;
namespace Lab1_Homework_Зламанюк
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#1
            Console.WriteLine("Введите первое число: ");
            int n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число: ");
            int n2 = int.Parse(Console.ReadLine());
            Console.WriteLine($"Сумма: {n1 + n2}");
            Console.WriteLine($"Разность: {n1 - n2}");
            Console.WriteLine($"Произведение: {n1 * n2}");
            Console.WriteLine($"Частное: {(double)n1 / n2}");
            Console.WriteLine();
            //#2
            Console.WriteLine("Введите ваше имя: ");
            string name = Console.ReadLine();
            Console.WriteLine("Введите ваш возраст: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите ваш любимый язык программирования: ");
            string lang = Console.ReadLine();
            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Тебе {age} лет.");
            Console.WriteLine($"Твой любимый язык программирования — {lang}.");
            Console.WriteLine();
            //#3
            Console.WriteLine("Введите значение a: ");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите значение b: ");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите значение c: ");
            int c = int.Parse(Console.ReadLine());
            int x = 5;
            double f = a * Math.Pow(x, 2) + b * x + c;
            Console.WriteLine($"Значение функции f(5): {f}");
            Console.WriteLine();
            //#4
            Console.Write("Введите ваше имя: ");
            string name1 = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int age1 = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш город: ");
            string city = Console.ReadLine();
            Console.Write("Введите ваше любимое число: ");
            int num = int.Parse(Console.ReadLine());
            Console.Write("Введите температуру в °С: ");
            int cel = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine("=== ПЕРСОНАЛЬНЫЙ ПРОФИЛЬ ===");
            Console.WriteLine();
            Console.WriteLine($"Привет, {name1}!");
            Console.WriteLine($"Тебе {age1} лет.");
            Console.WriteLine($"В следующем году тебе будет {age1 + 1}.");
            Console.WriteLine();
            Console.WriteLine($"Ты живешь в городе {city}.");
            double num2 = Math.Pow(num, 2);
            Console.WriteLine($"Твое любимое число: {num} (в квадрате: {num2})");
            Console.WriteLine();
            Console.WriteLine("Температура за окном: ");
            Console.WriteLine($"В Цельсиях: {cel}°С");
            double fah = (cel * 1.8) + 32;
            Console.WriteLine($"В Фаренгейтах: {fah}°F");
        }
    }
}