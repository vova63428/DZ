using System;

namespace BodyMassIndex
{
    /// <summary>
    /// Представляет результат расчета ИМТ
    /// </summary>
    public class BMIResult
    {
        public double Value { get; private set; }
        public BMICategory Category { get; private set; }
        public string Recommendation { get; private set; }

        public BMIResult(double value, BMICategory category, string recommendation = "")
        {
            Value = value;
            Category = category;
            Recommendation = recommendation;
        }

        public override string ToString()
        {
            return $"ИМТ: {Value:F2} - {GetCategoryDescription()}";
        }

        private string GetCategoryDescription()
        {
            switch (Category)
            {
                case BMICategory.Underweight:
                    return "Недостаточный вес";
                case BMICategory.Normal:
                    return "Нормальный вес";
                case BMICategory.Overweight:
                    return "Избыточный вес";
                case BMICategory.Obesity:
                    return "Ожирение";
                default:
                    return "Не определено";
            }
        }
    }

    /// <summary>
    /// Категории ИМТ согласно ВОЗ
    /// </summary>
    public enum BMICategory
    {
        Underweight,    // менее 18.5
        Normal,         // 18.5 - 24.9
        Overweight,     // 25 - 29.9
        Obesity         // 30 и более
    }
}