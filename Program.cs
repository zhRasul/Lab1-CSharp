using System;

class Program
{
    static void Main()
    {
        // Задание 1
        Console.WriteLine("=== Информация о студенте ===");
        Console.WriteLine("Имя: Расул");
        Console.WriteLine("Возраст: 18 лет");
        Console.WriteLine("Группа: ТОСВТ9-1-24");
        Console.WriteLine("Специальность: IT-техник");

        // Задание 2
        Console.WriteLine("\n=== Переменные ===");
        int age = 18;
        double height = 1.77;
        string name = "Расул";
        bool isStudent = true;

        Console.WriteLine("Имя: " + name);
        Console.WriteLine("Возраст: " + age);
        Console.WriteLine("Рост: " + height);
        Console.WriteLine("Студент: " + isStudent);

        // Задание 3
        Console.WriteLine("\n=== Арифметические операторы ===");
        int a = 20;
        int b = 3;

        Console.WriteLine("Сложение: " + (a + b));
        Console.WriteLine("Вычитание: " + (a - b));
        Console.WriteLine("Умножение: " + (a * b));
        Console.WriteLine("Деление: " + (a / b));
        Console.WriteLine("Остаток: " + (a % b));

        // Задание 4
        Console.WriteLine("\n=== Операторы сравнения и логики ===");
        int number = 10;
        int studentAge = 25;

        bool isPositive = number > 0;
        Console.WriteLine("Число положительное: " + isPositive);

        bool inRange = studentAge >= 18 && studentAge <= 65;
        Console.WriteLine("В рабочем возрасте: " + inRange);

        bool logicalOr = number > 0 || studentAge < 18;
        Console.WriteLine("Условие ИЛИ: " + logicalOr);
    }
}