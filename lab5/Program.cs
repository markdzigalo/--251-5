using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace lab5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Название подарка (Enter — по умолчанию): ");
            string title = Console.ReadLine();

            var builder = new GiftBuilder()
                .SetName(string.IsNullOrWhiteSpace(title) ? "Новогодний подарок №1" : title);

            string filePath = Path.Combine(AppContext.BaseDirectory, "sweets.txt");

            if (File.Exists(filePath))
            {
                builder.LoadFromFile(filePath);
            }
            else
            {
                builder
                    .AddSweet(new ChocolateCandy("Мишка косолапый", 18, 48.5, 180, "Ореховое пралине"))
                    .AddSweet(new ChocolateCandy("Трюфель праздничный", 15, 42.0, 120, "Какао-крем"))
                    .AddSweet(new CaramelCandy("Барбарис", 8, 84.0, 240, "Барбарис", false))
                    .AddSweet(new WaffleCandy("Вафельный батончик", 24, 39.0, 150, "В глазури"))
                    .AddSweet(new MarmaladeCandy("Мармеладная ёлочка", 20, 54.0, 150, "Ёлочка"));
            }

            NewYearGift gift = builder.Build();

            Console.WriteLine();
            Console.WriteLine(gift.GetInfo());

            Console.WriteLine("=== Сортировка по содержанию сахара (г/100г) ===");
            foreach (Sweet sweet in gift.SortBySugarPer100g())
            {
                Console.WriteLine(sweet.GetInfo());
            }

            double minSugar = 40.0;
            double maxSugar = 60.0;

            Console.WriteLine($"\n=== Сладости с содержанием сахара от {minSugar} до {maxSugar} г/100г ===");
            List<Sweet> found = gift.FindBySugarRange(minSugar, maxSugar);

            if (found.Count == 0)
            {
                Console.WriteLine("Ничего не найдено.");
            }
            else
            {
                foreach (Sweet sweet in found)
                {
                    Console.WriteLine(sweet.GetInfo());
                }
            }
        }
    }
}
