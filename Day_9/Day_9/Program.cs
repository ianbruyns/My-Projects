using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_9
{
    internal class Program
    {
        static double BalanceCheck()
        {
            double num = 0;
            Console.WriteLine("Type in you balance");
            num = double.Parse(Console.ReadLine());
            return num;
        }
        static double WithdrawCal(double num)
        { 
            double num1 = 0;
            Console.WriteLine("How much do you want to withdraw: ");
            num1 = double.Parse(Console.ReadLine());
            if (num1 > num)
            {
                Console.WriteLine("Insuffiecient Funds");
            }
            else
            {
                num = num - num1; //num-= num1
                
            }
            Console.WriteLine($" {num}");
            return num;

        }
        static double DepositCal()
        {
            double num2 = 0;
            Console.WriteLine("how much do you want to deposit: ");
            num2 = double.Parse(Console.ReadLine());
            return num2;

        }
        


        enum Menu
        {
            Balance = 1,
            Withdraw,
            Deposit,
            Exit
        }

        static void Main(string[] args)
        {
            Menu choice = new Menu();

            do
            {
                Console.WriteLine("1.Balance");
                Console.WriteLine("2.Withdraw");
                Console.WriteLine("3.Deposit");
                Console.WriteLine("4.Exit");
                Console.WriteLine("Choose a option: ");
                choice = (Menu)int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case Menu.Balance:
                        double num= BalanceCheck();
                        break;
                    case Menu.Withdraw:
                        num = WithdrawCal(num);
                        break;
                    case Menu.Deposit:   
                        DepositCal();
                        break;
                    case Menu.Exit:
                        break;
                    default:
                        break;
                }


            } while (true);
        }
    }
}
