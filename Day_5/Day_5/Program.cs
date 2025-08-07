using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace Day_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string email = "";
            //string stop = "Y";
            //List<string> emails = new List<string>();

            //while(stop == "N")
            //{

            //    Console.WriteLine("Add email: ");
            //    email = Console.ReadLine();

            //    if (email.Contains("@"))
            //    {
            //        emails.Add(email);

            //    }
            //    Console.WriteLine("add moreY/N: ");
            //    stop = Console.ReadLine().ToUpper();

            //}
            //foreach (string item in emails)
            //{
            //    if (item.Contains("gmail"))
            //    {
            //        Console.WriteLine(item);
            //    }
            //}

            //string exit = "";
            //int num1, num2, result;
            //while (exit != "5")
            //{

            //    Console.WriteLine("1.Add");
            //    Console.WriteLine("2.Subtract");
            //    Console.WriteLine("3.Mutiply");
            //    Console.WriteLine("4.Divide");
            //    Console.WriteLine("5.Exit");
            //    Console.WriteLine("Choose one: ");
            //    exit = Console.ReadLine();

            //    if (exit == "1")
            //    {
            //        Console.WriteLine("First number");
            //        num1 = Convert.ToInt32(Console.ReadLine());
            //        Console.WriteLine("Second number");
            //        num2 = Convert.ToInt32(Console.ReadLine());
            //        result = num1 + num2;
            //        Console.WriteLine(result);

            //    }
            //    if (exit == "2") {
            //        Console.WriteLine("First number");
            //        num1 = Convert.ToInt32(Console.ReadLine());
            //        Console.WriteLine("Second number");
            //        num2 = Convert.ToInt32(Console.ReadLine());
            //        result = num1 - num2;
            //        Console.WriteLine(result);
            //    }
            //    if (exit == "3")
            //    {
            //        Console.WriteLine("First number");
            //        num1 = Convert.ToInt32(Console.ReadLine());
            //        Console.WriteLine("Second number");
            //        num2 = Convert.ToInt32(Console.ReadLine());
            //        result = num1 * num2;
            //        Console.WriteLine(result);
            //    }
            //    if (exit == "4")
            //    {
            //        Console.WriteLine("First number");
            //        num1 = Convert.ToInt32(Console.ReadLine());
            //        Console.WriteLine("Second number");
            //        num2 = Convert.ToInt32(Console.ReadLine());
            //        if (num1 == 0 || num2 == 0)
            //        {
            //            Console.WriteLine("invalid");

            //        }
            //        else {
            //            result = num1 / num2;
            //            Console.WriteLine(result);
            //        }

            //    }
            //    if (exit == "5") {
            //        Console.WriteLine("exiting");

            //    }

            //}
            //    Console.WriteLine("First number");
            //    num1 = Convert.ToInt32(Console.ReadLine());
            //    Console.WriteLine("Second number");
            //    num2 = Convert.ToInt32(Console.ReadLine());
            //    switch (exit)
            //    {

            //        case "1":
            //            result = num1 + num2;
            //            Console.WriteLine(result);
            //            break;
            //        case "2":
            //            result = num2 - num1;
            //            Console.WriteLine(result);
            //            break;
            //        case "3":
            //            result = num1 * num2;
            //            Console.WriteLine(result);
            //            break;
            //        case "4":
            //            result = num1 / num2;
            //            Console.WriteLine(result);
            //            break;
            //        case "5":
            //            Environment.Exit(0);
            //            break;
            //        default:
            //            Console.WriteLine("Invalid");
            //            break;
            //    }

            //}

            //Random result = new Random();
            //int num1, num2;

            //for (int i = 0; i < 6; i++)
            //{
            //    num1 = result.Next(1,53);

            //    Console.WriteLine(num1);
            //}

            Random rnd = new Random();
            string exit = "";
            int num1, 
                num2
                , result;

            while(exit != "5")
            {
                num1 = rnd.Next(1, 100);
                num2 = rnd.Next(1, 100);
                Console.WriteLine("1.Add");
                Console.WriteLine("2.Subtract");
                Console.WriteLine("3.Mutiply");
                Console.WriteLine("4.Divide");
                Console.WriteLine("5.Exit");
                Console.WriteLine("Choose one: ");
                exit = Console.ReadLine();


                switch (exit)
                {
                    case "1":
                        Console.WriteLine($"{num1} + {num2}");
                        Console.WriteLine("what is the answer: ");
                        result = Convert.ToInt32(Console.ReadLine());

                        if (result == num1 + num2)
                        {
                            Console.WriteLine("correct");
                            Console.WriteLine(result = (num1+num2));
                        }
                        else
                        {
                            Console.WriteLine("incorrect");
                            Console.WriteLine(result = (num1 + num2));
                        }
                            break;
                    case "2":
                        Console.WriteLine($"{num1} - {num2}");
                        Console.WriteLine("what is the answer: ");
                        result = Convert.ToInt32(Console.ReadLine());

                        if (result == num1 - num2)
                        {
                            Console.WriteLine("correct");
                            Console.WriteLine(result = (num1 - num2));
                        }
                        else
                        {
                            Console.WriteLine("incorrect");
                            Console.WriteLine(result = (num1 - num2));
                        }
                        break;
                    case "3":
                        Console.WriteLine($"{num1} * {num2}");
                        Console.WriteLine("what is the answer: ");
                        result = Convert.ToInt32(Console.ReadLine());

                        if (result == num1 * num2)
                        {
                            Console.WriteLine("correct");
                            Console.WriteLine(result = (num1 * num2));
                        }
                        else
                        {
                            Console.WriteLine("incorrect");
                            Console.WriteLine(result = (num1 * num2));
                        }
                        break;
                    case "4":
                        Console.WriteLine($"{num1} / {num2}");
                        Console.WriteLine("what is the answer: ");
                        result = Convert.ToInt32(Console.ReadLine());

                        if (result == num1 / num2)
                        {
                            if (num1 <= num2)
                            {
                                Console.WriteLine("correct");
                                Console.WriteLine(result = (num1 / num2));
                            }
                        }
                        else
                        {
                            Console.WriteLine("incorrect");
                            Console.WriteLine(result = (num1 / num2));
                        }
                        break;
                    case "5":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid");
                        break;
                }

            }










        }
    }
}
