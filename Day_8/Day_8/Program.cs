using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Day_8
{   
    
    internal class Program
    {
        static List<int> expense = new List<int>();
        static List<int> expenses = new List<int>();

        static void AddExpenses()
        {
            int num = 0;
            Console.WriteLine("Add expense");
            num = Convert.ToInt32(Console.ReadLine());
            expense.Add(num);
        }

        static void ExpenseRemove()
        {
            for(int i = 0; i < expense.Count; i++)
            {
                if(expense[i] > 1000)
                {
                    expenses.Add(expense[i]);
                    expense.Remove(expense[i]);
                }
            }
            foreach (int num in expenses)
            {
                Console.WriteLine(num);
            }

        }
        static void DisplayAll()
        {
            foreach (int num in expense)
            {
                Console.WriteLine(num);
            }
            foreach (int num2 in expenses)
            {
                Console.WriteLine(num2);
            }
        }

        enum Menu
        {
            Add = 1,
            Remove,
            Display,
            Exit
        }
        static void Main(string[] args)
        {
            Menu choice = new Menu();

            do
            {
                Console.WriteLine("1.Add expense");
                Console.WriteLine("2.Remove expense above R1000");
                Console.WriteLine("3.Display All Expenses");
                Console.WriteLine("4.Exit");
                Console.WriteLine("Choose an option: ");
                choice = (Menu)int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case Menu.Add:
                        AddExpenses();
                        break;
                    case Menu.Remove:
                        ExpenseRemove();
                        break;
                    case Menu.Display:
                        DisplayAll();
                        break;
                    case Menu.Exit:
                        break;
                    default:
                        break;
                }


            }
            while (true);


        }
    }
}
