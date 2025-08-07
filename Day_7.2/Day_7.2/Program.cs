using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Day_7._2
{
  
    internal class Program
    {
        //global variables
        static List<string> studentList = new List<string>();
        static List<double> resultList = new List<double>();
        //creating a method to display menu and viod is for display
        static void ShowMenu()
        {
            //inside method any code
            Console.WriteLine("Student Grade Tracker");
            Console.WriteLine("=====================");
            Console.WriteLine("1.Add Students");
            Console.WriteLine("2.find Students");
            Console.WriteLine("3.Show all Students");
            Console.WriteLine("4.Show Distictions");
            Console.WriteLine("5.Exit");

        }

        /// <summary>
        /// to add a student
        /// </summary>
        static void AddStudent()
        {
            string studentName = "";
            Console.WriteLine("Student nname: ");
            studentName = Console.ReadLine();
            studentList.Add(studentName);
        }
        
        /// <summary>
        /// this method displays all students
        /// </summary>
        static void DisplayAll()
        {
            foreach (string item in studentList) {

                Console.WriteLine(item);
            }

        }

        /// <summary>
        /// shows the distictions
        /// </summary>
        static void ShowDistictions()
        {
            foreach (double item in resultList)
            {
                if (item >= 70)
                {
                    Console.WriteLine(item);
                }
            }
        }

        enum Menu
        {
            Add = 1,
            ViewAll,
            ViewDistinction,
            Exit
        }
        /// <summary>
        /// This method displays the menu
        /// </summary>
        static void Main(string[] args)
        {
            Menu choice;
            //tell cssharp to call a method
            do
            {
                ShowMenu();
                Console.WriteLine("Choose an option: ");
                choice = (Menu)int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case Menu.Add:
                        AddStudent();
                        break;
                    case Menu.ViewAll:
                        DisplayAll();
                        break;
                    case Menu.ViewDistinction:
                        ShowDistictions();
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
