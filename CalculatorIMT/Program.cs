using System;

namespace BodyMassIndex
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var calculator = new BMICalculator();
            var consoleUI = new ConsoleUI(calculator);

            consoleUI.Run();
        }
    }
}