using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace Project
{
    public class CalculatorApp
    {
        private readonly Calculator calculator = new Calculator();

        public void Run()
        {
            Console.WriteLine("=== Standard Calculator ===");
            Console.WriteLine("Operations: +  -  *  /");
            Console.WriteLine("Type 'r' to reset or 'q' to quit.\n");

            while (true)
            {
                Console.Write("Enter first number (or 'q' to quit): ");
                string input1 = Console.ReadLine();

                if (input1 == "q") break;
                if (input1 == "r")
                {
                    Console.Clear();
                    Console.WriteLine("Calculator reset.\n");
                    continue;
                }

                if (!double.TryParse(input1, out double num1))
                {
                    Console.WriteLine("Invalid input. Try again.\n");
                    continue;
                }

                Console.Write("Enter operator (+, -, *, /): ");
                string op = Console.ReadLine();

                Console.Write("Enter second number: ");
                string input2 = Console.ReadLine();

                if (!double.TryParse(input2, out double num2))
                {
                    Console.WriteLine("Invalid input. Try again.\n");
                    continue;
                }

                double result = 0;
                bool valid = true;

                switch (op)
                {
                    case "+":
                        result = calculator.Add(num1, num2);
                        break;
                    case "-":
                        result = calculator.Subtract(num1, num2);
                        break;
                    case "*":
                        result = calculator.Multiply(num1, num2);
                        break;
                    case "/":
                        result = calculator.Divide(num1, num2);
                        break;
                    default:
                        Console.WriteLine("Invalid operator.\n");
                        valid = false;
                        break;
                }

                if (valid)
                {
                    Console.WriteLine($"Result: {result}\n");
                }
            }

            Console.WriteLine("Goodbye!");
        }
    }
}

