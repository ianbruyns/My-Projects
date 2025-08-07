using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_10
{
    internal class Program
    {
        static double height = 0;
        static double weight = 0;
        static void Detail()
        {
            Console.Write("Enter your height in meters: ");
            height = double.Parse(Console.ReadLine());

            Console.Write("Enter your weight in kilograms: ");
            weight = double.Parse(Console.ReadLine());
        }

        //exception handeling

        static double CalculateBMI(double weight, double height)
        {
            return weight / (height * height);
        }

        static string CheckBMI(double weight, double height)
        {
            double bmi = CalculateBMI(weight, height);

            if (bmi < 18.5)
                return "Underweight";
            else if (bmi <= 25)
                return "Normal";
            else
                return "Overweight";
        }


        enum BMI
        {
            details = 1,
            Display,
            Exit
        }
        static void Main(string[] args)
        {
            BMI choice;

            do
            {
                Console.WriteLine("\n--- BMI Calculator ---");
                Console.WriteLine("1. Enter Details");
                Console.WriteLine("2. Display BMI Result");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");

                
                bool valid = Enum.TryParse(Console.ReadLine(), out choice);

                if (!valid || (int)choice < 1 || (int)choice > 3)
                {
                    Console.WriteLine("Invalid option. Try again.");
                    continue;
                }

                switch (choice)
                {
                    case BMI.details:
                        Detail();
                        break;
                    case BMI.Display:
                        if (height > 0 && weight > 0)
                        {
                            string result = CheckBMI(weight, height);
                            Console.WriteLine($"Your BMI is: {CalculateBMI(weight, height):F2}");
                            Console.WriteLine($"BMI Category: {result}");
                        }
                        else
                        {
                            Console.WriteLine("Please enter your height and weight first (Option 1).");
                        }
                        break;
                    case BMI.Exit:
                        Console.WriteLine("Exiting program...");
                        return;
                }

            } while (true);

        }
    }
}
