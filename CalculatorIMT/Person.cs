namespace BodyMassIndex
{
    /// <summary>
    /// Представляет человека с его физическими параметрами
    /// </summary>
    public class Person
    {
        public double Height { get; set; } // в метрах
        public double Weight { get; set; } // в килограммах

        public Person(double height, double weight)
        {
            Height = height;
            Weight = weight;
        }

        /// <summary>
        /// Проверяет корректность параметров человека
        /// </summary>
        public bool IsValid()
        {
            return Height > 0 && Height < 3 && Weight > 0 && Weight < 500;
        }

        public override string ToString()
        {
            return $"Рост: {Height:F2} м, Вес: {Weight:F1} кг";
        }
    }
}