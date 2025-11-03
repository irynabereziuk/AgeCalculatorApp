//4 варіант:Калькулятор віку
//Завдання: Створити програму, яка запитує поточний рік та рік народження користувача (цілі числа), а потім обчислює його приблизний вік.
using System;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Введіть поточний рік: ");
        int currentYear = int.Parse(Console.ReadLine());
        Console.Write("Введіть Ваш рік народження: ");
        int birthYear = int.Parse(Console.ReadLine());
        int age = currentYear - birthYear;
        Console.WriteLine($"Ваш приблизний вік: {age} років.");
    }
}

