using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_7._3
{
    internal class Program
    {
        static List<string>items = new List<string>();
        static List<string> category = new List<string> {"card, anime, game, book" };

        static void AddItem()
        {
            string item,
            categoryitem;
            Console.WriteLine("Add item: ");
            item = Console.ReadLine();
            items.Add(item);

            Console.WriteLine("what category is the item in: card, game, anime, book: ");
            categoryitem = Console.ReadLine();
            category.Add(categoryitem);
        }

        static void ShowAll()
        {
            foreach (string product in items)
            {
                Console.WriteLine(product);
            }
        }

        static void ItemCategory()
        {
            string sortItem,
            displayItem;
            Console.WriteLine("What category: ");
            sortItem = Console.ReadLine();

            if (sortItem.Contains("anime"))
            {
                foreach (string sitem in category)
                {
                    Console.WriteLine(sitem.Contains(sortItem));
                    displayItem = Console.ReadLine();

                    Console.WriteLine($"this is your item { displayItem}");

                }
                

            }
          

        }

        static void FindItem()
        {
            string findItem;
            int index = 0;
            Console.WriteLine("What item you want: ");
            findItem = Console.ReadLine();
            bool found = false;

            for (int i = 0; i < items.Count; i++) {

                if (items[i] == findItem)
                {
                    index = i;
                    found = true;
                }
            }
            if (found) {

                Console.WriteLine($"the item was found at index {index}");
                Console.WriteLine(findItem[index]);
                Console.WriteLine(category[index]);
            }

        }

        static void MenuEnd()
        {
            Console.ReadLine();
        }
        enum Menu
        {
            Add= 1,
            ViewAll,
            ShowItem,
            Find,
            Exit

        }
        static void Main(string[] args)
        {
            Menu choice;

            do
            {
                Console.WriteLine("1.Add Item");
                Console.WriteLine("2.Show all Items");
                Console.WriteLine("3.Show item by category");
                Console.WriteLine("4.Search item");
                Console.WriteLine("5.Exit");
                Console.WriteLine("Choose an options: ");
                choice = (Menu)int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case Menu.Add:
                        AddItem();
                        break;
                    case Menu.ViewAll:
                        ShowAll();
                        break;
                    case Menu.ShowItem:
                        ItemCategory();
                        break;
                    case Menu.Find:
                        FindItem();
                        break;
                    case Menu.Exit:
                        MenuEnd();
                        break;
                    default:
                        break;
                }

            }while(true);
        }
    }
}
