using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_10._3
{
    internal class Program
    {
        static List<string> InventoryItems = new List<string>();

        enum InventoryType
        {
            Laptop =1, 
            Textbook,
            Mug,
            Headphones,
            USBDrive
        }

        static void DisplayMenu()
        {
            Console.WriteLine("1.Add item");
            Console.WriteLine("2.Remove item");
            Console.WriteLine("3.Display all");
            Console.WriteLine("4.Search for item");
            Console.WriteLine("5.Exit");


        }

        enum Menu
        {
            AddItem=1,
            RemoveItem,
            DisplayAll,
            Seearch,
            Exit
        }

        static void AddItem()
        {
            Console.WriteLine("enter item name: ");
            string isName = Console.ReadLine();
            Console.WriteLine("Enter item quantity: ");
            string quantity = Console.ReadLine();
            Console.WriteLine("Enter inventory type: ");
            //InventoryType type = (InventoryType)int.Parse(Console.ReadLine());
            foreach (var item in Enum.GetValues(typeof(InventoryType)))
            {
                Console.WriteLine(item);   
            }
            Console.WriteLine("Select the item type by number: ");
            string inventorytype = ((InventoryType) int.Parse(Console.ReadLine())).ToString();
            string fullName;
            fullName = isName + "-" + quantity + "-" + inventorytype;
            InventoryItems.Add(fullName);
        }

        static void RemoveItem() 
        {
            Console.WriteLine("which item you want to remove: ");
            string removeItem = Console.ReadLine();
            InventoryItems.Remove(removeItem);
        }

        static void DisplayAll()
        {
            foreach (string itemType in InventoryItems) 
            {
                Console.WriteLine(itemType);
            }
        }

        static void Seearch()
        {
            Console.WriteLine("type the item to search for: ");
            string searchItem = Console.ReadLine();
            bool found = false;
            foreach (string item in InventoryItems)
            {
                if (item.Contains(searchItem))
                {
                    Console.WriteLine("Item found");
                    Console.WriteLine(item);
                    found = true;
                }
               
            }
            if (!found) 
            {
                Console.WriteLine("Item not found");
            }

        }

        static void BubbleSort(string[] studentNames, int[] results)
        {
            int lenght = studentNames.Length;
            for (int i = 0; i < lenght; i++)
            {
                for (int j = 0; j < lenght; j++)
                {

                    if (results[j] > results[j + 1])
                    {
                        int temp = results[j];
                        results[j] = results[j + 1];
                        results[j + 1] = temp;

                        string tempName = studentNames[j];
                        studentNames[j] = studentNames[j + 1];
                        studentNames[j+1] = tempName;
                    }

                }
            }
        }

        static void Main(string[] args)
        {
            int studentcount = 0;
            Console.WriteLine("hoe may students: ");
            studentcount = int.Parse(Console.ReadLine());
            string[] StudentNames = new string[studentcount];
            int[] studentResult = new int[studentcount];

            for (int i = 0; i < studentcount; i++)
            {
                Console.WriteLine("enter student name: ");
                string name = Console.ReadLine().Trim().ToLower();
                string firstLetter = name[0].ToString().ToUpper();
                name.Replace(name.Substring(1), firstLetter);
                Console.WriteLine(name);
                Console.WriteLine("Enter Student result: ");
                studentResult[i] = int.Parse(Console.ReadLine());
            }

            Menu choice = new Menu();
            do
            {
                DisplayMenu();
                Console.WriteLine("type your choice: ");
                choice = (Menu)int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case Menu.AddItem:
                        AddItem();
                        break;
                    case Menu.RemoveItem:
                        RemoveItem();
                        break;
                    case Menu.DisplayAll:
                        DisplayAll();
                        break;
                    case Menu.Seearch:
                        Seearch();
                        break;
                    case Menu.Exit:
                        break;
                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }

            }while (choice != Menu.Exit);
            
            BubbleSort(StudentNames, studentResult);

        }
    }
}
