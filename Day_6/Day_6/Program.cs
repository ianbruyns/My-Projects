 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int num1,num2;
            //string productname, answer;

            //List<int> price = new List<int>();
            //List<string> product = new List<string>();

            //while (true) {

            //    Console.WriteLine("add a product: ");
            //    productname = Console.ReadLine();

            //    product.Add(productname);

            //    Console.WriteLine("add prices: ");
            //    num1 = Convert.ToInt32(Console.ReadLine());

            //    price.Add(num1);



            //    Console.WriteLine("add another product Y/N: ");
            //    answer = Console.ReadLine().ToUpper();

            //    if (answer == "Y")
            //    {
            //        Console.WriteLine("add product: ");
            //        productname = Console.ReadLine();
            //        product.Add(productname);

            //    }
            //    else
            //    {
            //        Console.ReadLine();
            //    }

            //    Console.WriteLine($"{productname}\t\t + {num1}");




            //}

            //int[] result = new int[3];
            //string[] name = new string[3];

            //for (int i = 0; i < result.Length; i++)
            //{
            //    Console.WriteLine($"tupe reult: {i +1} ");
            //    result[i] = int.Parse(Console.ReadLine());
            //}

            //for (int i = 0; i < result.Length; i++) {

            //    Console.WriteLine(result[i]);

            //}

            //double average = result.Average();
            //Console.WriteLine($"Average :  {average}");

            //Console.WriteLine("1.Maths");
            //Console.WriteLine("2.English");
            //Console.WriteLine("3.Bussniss studies");
            //Console.WriteLine("4.Computer Litracy");
            //Console.WriteLine("5.LO");

            //string subject;
            //string[] subjects = new string[5];

            //for (int i = 0; i < subjects.Length; i++) {

            //    Console.WriteLine("Type subject: ");
            //    subject = Console.ReadLine();
            //    subjects[i] = subject;

            //}
            //for (int i = 0; i < subjects.Length; i++) {

            //    Console.WriteLine($"{i + 1} Subject: {subjects[i]} ");
            //}

            //Console.WriteLine("Type in number of students please : ");

            //int[,] results = new int[4, 3];

            //for (int row = 0; row < 4; row++)
            //{

            //    Console.WriteLine("*");
            //    for (int col = 0; col < 3; col++)
            //    {

            //        Console.Write("*");

            //    }
            //    Console.WriteLine();
            //}

            //int height = 5; 

            //for (int i = 1; i <= height; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("* ");
            //    }
            //    Console.WriteLine();
            //}

            int height = 5;

            for (int i = 1; i <= height; i++)
            {
               
                for (int space = 1; space <= height - i; space++)
                {
                    Console.Write(" ");
                }

                
                for (int star = 1; star <= i; star++)
                {
                    Console.Write("* ");
                }

                Console.WriteLine();
            }








        }
    }
}
