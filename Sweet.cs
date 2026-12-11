using System;

namespace lab5
{
    
    public abstract class Sweet
    {
        public string Name { get; }
        public double WeightGrams { get; }
        public double SugarPer100g { get; }
        public int ShelfLifeDays { get; }

        public double TotalSugarGrams =>
            Math.Round(WeightGrams * SugarPer100g / 100.0, 2);

        protected Sweet(string name, double weightGrams, double sugarPer100g, int shelfLifeDays)
        {
            Name = name;
            WeightGrams = weightGrams;
            SugarPer100g = sugarPer100g;
            ShelfLifeDays = shelfLifeDays;
        }

        public (double weight, double sugarPer100g, double totalSugar, int shelfLife) GetSortValues()
        {
            return (WeightGrams, SugarPer100g, TotalSugarGrams, ShelfLifeDays);
        }

        public abstract string GetInfo();
        public abstract string ShortInfo();
    }


    public sealed class ChocolateCandy : Sweet
    {
        public string Filling { get; }

        public ChocolateCandy(string name, double weightGrams, double sugarPer100g,
            int shelfLifeDays, string filling)
            : base(name, weightGrams, sugarPer100g, shelfLifeDays)
        {
            Filling = filling;
        }

        public override string GetInfo()
        {
            return $"[Шоколадная конфета] {Name} | Начинка: {Filling} | Вес: {WeightGrams} г | " +
                   $"Сахар: {SugarPer100g} г/100г ({TotalSugarGrams} г) | Годность: {ShelfLifeDays} дн.";
        }

        public override string ShortInfo()
        {
            return $"  • {Name} (шоколадная, начинка: {Filling}) — {WeightGrams} г, сахар: {SugarPer100g} г/100г\n";
        }
    }


    public sealed class CaramelCandy : Sweet
    {
        public string Flavor { get; }
        public bool HasFilling { get; }

        public CaramelCandy(string name, double weightGrams, double sugarPer100g,
            int shelfLifeDays, string flavor, bool hasFilling)
            : base(name, weightGrams, sugarPer100g, shelfLifeDays)
        {
            Flavor = flavor;
            HasFilling = hasFilling;
        }

        public override string GetInfo()
        {
            string fillingText = HasFilling ? "с начинкой" : "без начинки";
            return $"[Карамель] {Name} | Вкус: {Flavor} ({fillingText}) | Вес: {WeightGrams} г | " +
                   $"Сахар: {SugarPer100g} г/100г ({TotalSugarGrams} г) | Годность: {ShelfLifeDays} дн.";
        }

        public override string ShortInfo()
        {
            string fillingText = HasFilling ? "с начинкой" : "без начинки";
            return $"  • {Name} (карамель, {Flavor}, {fillingText}) — {WeightGrams} г, сахар: {SugarPer100g} г/100г\n";
        }
    }

 
    public sealed class WaffleCandy : Sweet
    {
        public string WaferType { get; }

        public WaffleCandy(string name, double weightGrams, double sugarPer100g,
            int shelfLifeDays, string waferType)
            : base(name, weightGrams, sugarPer100g, shelfLifeDays)
        {
            WaferType = waferType;
        }

        public override string GetInfo()
        {
            return $"[Вафельная конфета] {Name} | Вафля: {WaferType} | Вес: {WeightGrams} г | " +
                   $"Сахар: {SugarPer100g} г/100г ({TotalSugarGrams} г) | Годность: {ShelfLifeDays} дн.";
        }

        public override string ShortInfo()
        {
            return $"  • {Name} (вафельная, {WaferType}) — {WeightGrams} г, сахар: {SugarPer100g} г/100г\n";
        }
    }

  
    public sealed class MarmaladeCandy : Sweet
    {
        public string Shape { get; }

        public MarmaladeCandy(string name, double weightGrams, double sugarPer100g,
            int shelfLifeDays, string shape)
            : base(name, weightGrams, sugarPer100g, shelfLifeDays)
        {
            Shape = shape;
        }

        public override string GetInfo()
        {
            return $"[Мармелад] {Name} | Форма: {Shape} | Вес: {WeightGrams} г | " +
                   $"Сахар: {SugarPer100g} г/100г ({TotalSugarGrams} г) | Годность: {ShelfLifeDays} дн.";
        }

        public override string ShortInfo()
        {
            return $"  • {Name} (мармелад, форма: {Shape}) — {WeightGrams} г, сахар: {SugarPer100g} г/100г\n";
        }
    }
}
