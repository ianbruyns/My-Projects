using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAY_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int num1 = 15, num2 = 25;

            //num1 = num1 + num2;
            //Console.WriteLine(num1);
            //Console.WriteLine(num2);
            //num1 = num1 + num2;
            //Console.WriteLine(num1);
            //Console.WriteLine(num2);

            //string name = "",
            //    surname = "";

            //Boolean prp = false;
            //double PRG161 = 0;

            //Console.WriteLine("What is your name: ");
            //name = Console.ReadLine();

            //Console.WriteLine("What is your surname: ");
            //surname = Console.ReadLine();

            //Console.WriteLine("Prp passed: ");
            //prp = Boolean.Parse(Console.ReadLine());

            //Console.WriteLine("PRG 161 mark you think you will get: ");
            //PRG161 = Double.Parse(Console.ReadLine());
            //Console.WriteLine("Your name is " + name + surname+ " did you pass prp " + prp+ " your projected mark for prg161 " + PRG161);

            //string module1 = "", module2 = "", module3 = "";
            //int num1 = 0, num2= 0, num3= 0;

            //Console.WriteLine("Your 1st module: ");
            //module1 = Console.ReadLine();

            //Console.WriteLine("Your 2nd module: ");
            //module2 = Console.ReadLine();

            //Console.WriteLine("Your 3rd module: ");
            //module3 = Console.ReadLine();

            //Console.WriteLine($"Your mark for first {module1}");
            //num1 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine($"Your mark for first {module2}");
            //num2 = Convert.ToInt32(Console.ReadLine()); 

            //Console.WriteLine($"Your mark for first {module3}");
            //num3 = Convert.ToInt32(Console.ReadLine());

            //int totavg = (num1 + num2 + num3)/3;

            //Console.WriteLine(totavg);

            //string sentence = "Today is tuesday";

            //Console.WriteLine(sentence.ToLower());
            //Console.WriteLine(sentence.Length);

            //string name = "";

            //Console.WriteLine("what is your name: ");
            //name = Console.ReadLine();
            //Console.WriteLine(name.Substring(0,1));
            //Console.WriteLine(name.Length);
            //Console.WriteLine(name.IndexOf('r'));

            string name = "", surname = "";
            string phone = "";
                

            Console.WriteLine("Type in the name: ");
            name = Console.ReadLine();

            Console.WriteLine("Type in the surname: ");
            surname = Console.ReadLine();

            Console.WriteLine("Type in the phone number: ");
            phone = Console.ReadLine();

            int surnamelenght = surname.Length;
            string password = (name.Substring(1, 2))+ (surname[surnamelenght-1]) + (phone.Contains("4")? "T" : "F");
            Console.WriteLine(password);

















        }
    }
}
