
using System;

namespace HelloApp
{
    internal class Program
    {
        private static readonly string[] Weather =
        {
            "солнечно",
            "облачно",
            "дождливо",
            "снежно",
            "ветрено"
        };

        private static void Main()
        {
            Console.Write("Привет! Как тебя зовут? ");
            string name = Console.ReadLine() ?? "Пользователь";

            Console.Write("В каком городе ты живёшь? ");
            string city = Console.ReadLine() ?? "неизвестный город";

            Random random = new Random();
            string weather = Weather[random.Next(Weather.Length)];

            Console.WriteLine();
            Console.WriteLine($"Приятно познакомиться, {name}!");
            Console.WriteLine($"Город проживания: {city}.");
            Console.WriteLine($"Сейчас в твоём городе условная погода: {weather}.");

            Console.WriteLine();
            Console.WriteLine("Нажми Enter для выхода.");
            Console.ReadLine();
        }
    }
}
