using System;

namespace BodyMassIndex
{
    /// <summary>
    /// Выполняет расчет индекса массы тела
    /// </summary>
    public class BMICalculator
    {
        private const double UNDERWEIGHT_LIMIT = 18.5;
        private const double NORMAL_LIMIT = 25.0;
        private const double OVERWEIGHT_LIMIT = 30.0;

        /// <summary>
        /// Рассчитывает ИМТ на основе параметров человека
        /// </summary>
        public BMIResult CalculateBMI(Person person)
        {
            if (person == null)
                throw new ArgumentNullException(nameof(person));

            if (!person.IsValid())
                throw new ArgumentException("Некорректные параметры человека");

            double bmiValue = person.Weight / (person.Height * person.Height);
            BMICategory category = DetermineCategory(bmiValue);
            

            return new BMIResult(bmiValue, category);
        }

        /// <summary>
        /// Определяет категорию ИМТ
        /// </summary>
        private BMICategory DetermineCategory(double bmi)
        {
            if (bmi < UNDERWEIGHT_LIMIT)
                return BMICategory.Underweight;
            else if (bmi < NORMAL_LIMIT)
                return BMICategory.Normal;
            else if (bmi < OVERWEIGHT_LIMIT)
                return BMICategory.Overweight;
            else
                return BMICategory.Obesity;
        }

       
    }
}