using System;

namespace BodyMassIndex
{
    /// <summary>
    /// Отвечает за взаимодействие с пользователем через консоль
    /// </summary>
    public class ConsoleUI
    {
        private readonly BMICalculator _calculator;

        public ConsoleUI(BMICalculator calculator)
        {
            _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        }

        public void Run()
        {
            DisplayHeader();

            Person person = GetPersonParameters();
            BMIResult result = _calculator.CalculateBMI(person);

            DisplayResult(person, result);

            WaitForExit();
        }

        private void DisplayHeader()
        {
            Console.Clear();
        }

        private Person GetPersonParameters()
        {
            double height = GetValidInput("рост", "метрах", 0.5, 3.0, "1,75");
            double weight = GetValidInput("вес", "килограммах", 1, 500, "70");

            return new Person(height, weight);
        }

        private double GetValidInput(string parameterName, string unit, double min, double max, string example)
        {
            while (true)
            {
                Console.Write($"Введите ваш {parameterName} (в {unit}, например {example}): ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out double value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Ошибка! Введите число от {min} до {max}.");
            }
        }

        private void DisplayResult(Person person, BMIResult result)
        {
            Console.WriteLine("Результат Расчёта:");
            Console.WriteLine($"{person}");
            Console.WriteLine($"{result}");
        }

        private void WaitForExit()
        {
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}