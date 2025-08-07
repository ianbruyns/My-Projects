using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_8._3
{
    internal class Program
    {
        static string[] modules = new string[5];
        static double[] results = new double[5];

        static void GetDetails()
        {
            for (int i = 0; i < modules.Length; i++)
            {
                Console.WriteLine($"type in module {i +1}");
                modules[i] = Console.ReadLine();
                Console.WriteLine($"Type the result {modules[i]}");
                results[i] = double.Parse(Console.ReadLine());
            }
        }

        static bool Distinction(double result)
        {
            if (result <= 70)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static void Display()
        {
            bool distiction;
            Console.WriteLine("Module\t\t\tResult\tDistinction");
            Console.WriteLine("==============================");

            for (int i = 0; i < modules.Length; i++)
            {
                distiction = Distinction(results[i]);
                Console.WriteLine($"{modules[i]}\t\t\t{results[i]}\t{distiction}");
            }
        }
        static void Main(string[] args)
        {
            //GetDetails();
            //Display();




        }
    }
}
