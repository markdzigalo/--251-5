using System;
using System.Collections.Generic;
using System.Linq;

namespace lab5
{

    internal static class LabTests
    {
        public static void RunAll()
        {
            int passed = 0;
            int failed = 0;

            Run("Общий вес подарка", TestTotalWeight, ref passed, ref failed);
            Run("Расчёт общего количества сахара", TestTotalSugar, ref passed, ref failed);
            Run("Сортировка по содержанию сахара", TestSortBySugar, ref passed, ref failed);
            Run("Сортировка по весу", TestSortByWeight, ref passed, ref failed);
            Run("Поиск по диапазону сахара", TestSugarRange, ref passed, ref failed);
            Run("Пустой подарок", TestEmptyGift, ref passed, ref failed);
            Run("Название подарка в GiftBuilder", TestBuilderName, ref passed, ref failed);
            Run("Создание разных типов сладостей", TestSweetTypes, ref passed, ref failed);

            Console.WriteLine();
            Console.WriteLine($"Результат тестов: пройдено {passed}, ошибок {failed}.");

            if (failed > 0)
            {
                throw new Exception("Некоторые тесты не пройдены.");
            }
        }

        private static void Run(string name, Action test, ref int passed, ref int failed)
        {
            try
            {
                test();
                passed++;
                Console.WriteLine("[OK] " + name);
            }
            catch (Exception ex)
            {
                failed++;
                Console.WriteLine("[ОШИБКА] " + name + ": " + ex.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
                throw new Exception(message);
        }

        private static void AssertEqual(double expected, double actual, string message)
        {
            Assert(Math.Abs(expected - actual) < 0.0001,
                $"{message}. Ожидалось: {expected}, получено: {actual}");
        }

        private static List<Sweet> CreateSweets()
        {
            return new List<Sweet>
            {
                new ChocolateCandy("Шоколадная", 20, 50, 100, "Орех"),
                new CaramelCandy("Карамель", 10, 80, 200, "Яблоко", false),
                new WaffleCandy("Вафельная", 30, 40, 150, "В глазури")
            };
        }

        private static void TestTotalWeight()
        {
            var gift = new NewYearGift("Тест", CreateSweets());
            AssertEqual(60, gift.GetTotalWeight(), "Неправильный общий вес");
        }

        private static void TestTotalSugar()
        {
            var sweet = new ChocolateCandy("Тестовая", 20, 50, 100, "Орех");

            AssertEqual(10, sweet.TotalSugarGrams, "Неправильно рассчитан сахар");
        }

        private static void TestSortBySugar()
        {
            var gift = new NewYearGift("Тест", CreateSweets());
            var sorted = gift.SortBySugarPer100g();
            Assert(sorted.Count == 3, "Количество сладостей изменилось");
            Assert(sorted[0].Name == "Вафельная", "Первой должна быть сладость с 40 г сахара");
            Assert(sorted[1].Name == "Шоколадная", "Второй должна быть сладость с 50 г сахара");
            Assert(sorted[2].Name == "Карамель", "Последней должна быть сладость с 80 г сахара");
        }

        private static void TestSortByWeight()
        {
            var gift = new NewYearGift("Тест", CreateSweets());
            var sorted = gift.SortByWeight();
            Assert(sorted[0].Name == "Карамель", "Первой должна быть самая лёгкая сладость");
            Assert(sorted[1].Name == "Шоколадная", "Второй должна быть конфета весом 20 г");
            Assert(sorted[2].Name == "Вафельная", "Последней должна быть самая тяжёлая сладость");
        }

        private static void TestSugarRange()
        {
            var gift = new NewYearGift("Тест", CreateSweets());
            var found = gift.FindBySugarRange(45, 60);
            Assert(found.Count == 1, "В диапазоне 45–60 должна найтись одна сладость");
            Assert(found[0].Name == "Шоколадная", "Найдена неправильная сладость");
        }

        private static void TestEmptyGift()
        {
            var gift = new NewYearGift("Пустой", new List<Sweet>());
            AssertEqual(0, gift.GetTotalWeight(), "Вес пустого подарка должен быть 0");
            Assert(gift.GetInfo().Contains("пуст"), "Описание должно сообщать, что подарок пуст");
            Assert(gift.SortBySugarPer100g().Count == 0, "Сортировка пустого списка должна быть пустой");
        }

        private static void TestBuilderName()
        {
            var gift = new GiftBuilder()
                .SetName("  Проверка  ")
                .AddSweet(new ChocolateCandy("Конфета", 10, 20, 30, "Крем"))
                .Build();

            Assert(gift.GetInfo().Contains("Проверка"), "Название подарка не установлено");
            Assert(!gift.GetInfo().Contains("  Проверка  "), "Пробелы по краям названия не удалены");
        }

        private static void TestSweetTypes()
        {
            Sweet chocolate = new ChocolateCandy("Шоколад", 10, 20, 30, "Крем");
            Sweet caramel = new CaramelCandy("Карамель", 10, 20, 30, "Лимон", true);
            Sweet waffle = new WaffleCandy("Вафля", 10, 20, 30, "Хрустящая");
            Sweet marmalade = new MarmaladeCandy("Мармелад", 10, 20, 30, "Кубик");

            Assert(chocolate.GetInfo().Contains("Шоколадная конфета"), "Не работает ChocolateCandy");
            Assert(caramel.GetInfo().Contains("с начинкой"), "Не работает CaramelCandy");
            Assert(waffle.GetInfo().Contains("Вафельная конфета"), "Не работает WaffleCandy");
            Assert(marmalade.GetInfo().Contains("Мармелад"), "Не работает MarmaladeCandy");
        }
    }
}
    