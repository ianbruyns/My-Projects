using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_8._2
{
    internal class Program
    {
        static void CheckVote(int age)
        {
            if(age >= 18)
            {
                Console.WriteLine("Can vote");
            }
            else
            {
                Console.WriteLine("can not vote");
            }
        }
        
        static void Dimensions(double width,double length)
        {
            double area = width * length;
            Console.WriteLine(area);
        }

        static int CalcShipCost(int weight,string location)
        {
            int price = 0;
            if(location == "local")
            {
                price = weight * 5;
                return price;

            }
            else if(location == "international")
            {
                price = weight * 10;
                return price;
            }
            return 0;
            
        }

        static void Main(string[] args)
        {
            //int age = 0;
            //Console.WriteLine("Type your age: ");
            //age = int.Parse(Console.ReadLine());
            //CheckVote(age);

            //double width,
            //    length;

            //Console.WriteLine("What is th width: ");
            //width = double.Parse(Console.ReadLine());
            //Console.WriteLine("Type the length: ");
            //length = double.Parse(Console.ReadLine());

            //Dimensions(width, length);

            int weight = 0;
            string location = "";

            Console.WriteLine("What is the weight: ");
            weight = int.Parse(Console.ReadLine());

            Console.WriteLine("Where is location Local/international: ");
            location = Console.ReadLine();

            int Shippingcost = CalcShipCost(weight, location);

            if (Shippingcost > 500) {

                Console.WriteLine("High import tax");
            }












        }  
    }
}
