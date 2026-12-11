using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace lab5
{
    public sealed class NewYearGift
    {
        private readonly List<Sweet> _sweets;
        public string GiftName { get; }

        public NewYearGift(string giftName, IEnumerable<Sweet> sweets)
        {
            GiftName = giftName;
            _sweets = sweets.ToList();
        }

        public double GetTotalWeight()
        {
            return Math.Round(_sweets.Sum(s => s.WeightGrams), 2);
        }

        public string GetInfo()
        {
            if (_sweets.Count == 0)
            {
                return "Подарок «" + GiftName + "» пуст.";
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Подарок: " + GiftName + " | Общий вес: " + GetTotalWeight() + " г");

            foreach (Sweet sweet in _sweets)
            {
                sb.Append(sweet.ShortInfo());
            }

            return sb.ToString();
        }

        public List<Sweet> SortBySugarPer100g()
        {
            return _sweets.OrderBy(s => s.GetSortValues().sugarPer100g).ToList();
        }

        public List<Sweet> SortByWeight()
        {
            return _sweets.OrderBy(s => s.GetSortValues().weight).ToList();
        }

        public List<Sweet> FindBySugarRange(double minSugarPer100g, double maxSugarPer100g)
        {
            return _sweets
                .Where(s => s.SugarPer100g >= minSugarPer100g &&
                            s.SugarPer100g <= maxSugarPer100g)
                .ToList();
        }
    }

    public sealed class GiftBuilder
    {
        private readonly List<Sweet> _items = new List<Sweet>();
        private string _giftName = "Детский новогодний подарок";

        public GiftBuilder SetName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                _giftName = name.Trim();
            }

            return this;
        }

        public GiftBuilder AddSweet(Sweet sweet)
        {
            _items.Add(sweet);
            return this;
        }

        public GiftBuilder LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return this;
            }

            CultureInfo inv = CultureInfo.InvariantCulture;

            foreach (string rawLine in File.ReadAllLines(filePath))
            {
                string line = rawLine.Trim();

                if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
                {
                    continue;
                }

                string[] parts = line.Split('|');

           
                if (parts.Length < 6)
                {
                    continue;
                }

                string type = parts[0].Trim().ToLowerInvariant();
                string name = parts[1].Trim();
                double weight = double.Parse(parts[2].Trim(), inv);
                double sugar = double.Parse(parts[3].Trim(), inv);
                int shelfLife = int.Parse(parts[4].Trim(), inv);
                string extra = parts[5].Trim();

                Sweet sweet;

                switch (type)
                {
                    case "chocolate":
                        sweet = new ChocolateCandy(name, weight, sugar, shelfLife, extra);
                        break;

                    case "caramel":
                  
                        bool hasFilling = parts.Length >= 7 &&
                            bool.Parse(parts[6].Trim());
                        sweet = new CaramelCandy(name, weight, sugar, shelfLife, extra, hasFilling);
                        break;

                    case "waffle":
                        sweet = new WaffleCandy(name, weight, sugar, shelfLife, extra);
                        break;

                    case "marmalade":
                        sweet = new MarmaladeCandy(name, weight, sugar, shelfLife, extra);
                        break;

                    default:
                    
                        continue;
                }

                _items.Add(sweet);
            }

            return this;
        }

        public NewYearGift Build()
        {
            return new NewYearGift(_giftName, _items);
        }
    }
}
