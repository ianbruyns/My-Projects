namespace PRG161_Milestone2FInal
{
    internal class Program
    {
        enum Menu
        {
            EnterNewCustomer = 1,
            AddNewBook,
            RentBooks,
            Checkout,
            ViewCustomers,
            Exit
        }

        //Ian bruyns 603188- 1
        //Thabangs Mabotja 604232-2
        //Tshegofatso Mokopane 604746-3
        //Zinani Nombuso sikhakhane 603579-4


        static List<int> bookIds = new List<int>();
        static List<string> bookTitles = new List<string>();
        static List<decimal> bookPrices = new List<decimal>();
        static List<bool> bookIsMagical = new List<bool>();

        static List<string> customerNames = new List<string>();
        static List<int> customerIds = new List<int>();
        static List<int> rentalBookIds = new List<int>();
        static List<int> rentalDays = new List<int>();
        static int currentCustomerIndex = -1;
        static int couponsEarned = 0;
        static int nextCustomerId = 1; //Track next customer ID

        static Random rnd = new Random();

        static void Main(string[] args)
        {
            Menu choice;
            bool running = true;
            while (running)
            {
                Console.WriteLine("\nMain Menu:");
                Console.WriteLine("1. Enter New Customer");
                Console.WriteLine("2. Add New Book");
                Console.WriteLine("3. Rent Books");
                Console.WriteLine("4. Checkout");
                Console.WriteLine("5. View Customers");
                Console.WriteLine("6. Exit");

                Console.Write("Select option: ");
                choice = (Menu)int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case Menu.EnterNewCustomer:
                        EnterCustomer();
                        break;
                    case Menu.AddNewBook:
                        AddBook();
                        break;
                    case Menu.RentBooks:
                        RentBooks();
                        break;
                    case Menu.Checkout:
                        Checkout();
                        break;
                    case Menu.ViewCustomers:
                        ViewCustomers();
                        break;
                    case Menu.Exit:
                        running = false;
                        Console.WriteLine("Exiting application.");
                        break;
                    default:
                        Console.WriteLine("Invalid choice, Try again.");
                        break;
                }
            }
        }

        static void EnterCustomer()//4
        {
            Console.Write("Enter customer name: ");
            string name = Console.ReadLine();
            customerNames.Add(name);
            customerIds.Add(nextCustomerId++); // Assign and increment customer ID
            currentCustomerIndex = customerNames.Count - 1;
            rentalBookIds.Clear();
            rentalDays.Clear();
            couponsEarned = 0;
            Console.WriteLine($"Customer '{name}' added with ID {customerIds[currentCustomerIndex]} and selected.");
        }

        static void ViewCustomers()//1
        {
            Console.WriteLine("\nCustomers:");
            for (int i = 0; i < customerNames.Count; i++)
            {
                Console.WriteLine($"ID: {customerIds[i]}, Name: {customerNames[i]}");
            }
        }

        static void AddBook()//3
        {
            Console.Write("Enter book title: ");
            string title = Console.ReadLine();

            Console.Write("Enter price per day: ");
            string priceInput = Console.ReadLine();
            decimal price = Convert.ToDecimal(priceInput);

            //Ask if book is magical
            Console.Write("Is this book magical? (yes/no): ");
            string magicalInput = Console.ReadLine().ToLower();
            bool isMagical = magicalInput == "yes";

            int id = bookIds.Count + 1;
            bookIds.Add(id);
            bookTitles.Add(title);
            bookPrices.Add(price);
            bookIsMagical.Add(isMagical); // Track magic status

            Console.WriteLine($"Book '{title}' added with ID {id}.");
        }

        static void RentBooks()//4
        {
            if (currentCustomerIndex == -1)
            {
                Console.WriteLine("No customer selected. Please enter a customer first.");
                return;
            }

            if (bookIds.Count == 0)
            {
                Console.WriteLine("No books available. Add books first.");
                return;
            }

            bool renting = true;
            while (renting)
            {
                Console.WriteLine("Available Books:");
                for (int i = 0; i < bookIds.Count; i++)
                {
                    Console.WriteLine($"{bookIds[i]}. {bookTitles[i]} - {bookPrices[i]:C} per day");
                }

                Console.Write("Enter book ID to rent (0 to stop): ");
                string idInput = Console.ReadLine();
                int bookId = Convert.ToInt32(idInput);

                if (bookId == 0)
                {
                    renting = false;
                    continue;
                }

                bool found = false;
                for (int i = 0; i < bookIds.Count; i++)
                {
                    if (bookIds[i] == bookId)
                    {
                        found = true;
                        Console.Write("Enter number of days to rent: ");
                        string daysInput = Console.ReadLine();
                        int days = Convert.ToInt32(daysInput);

                        rentalBookIds.Add(bookId);
                        rentalDays.Add(days);
                        Console.WriteLine($"Added '{bookTitles[i]}' for {days} days.");
                        break;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("Invalid book ID.");
                }
            }
        }

        static void Checkout()//1 and 3
        {
            if (currentCustomerIndex == -1)
            {
                Console.WriteLine("No customer selected. Please enter a customer first.");
                return;
            }

            if (rentalBookIds.Count == 0)
            {
                Console.WriteLine("No items in cart.");
                return;
            }

            Console.WriteLine($"\nCheckout for {customerNames[currentCustomerIndex]}:");
            decimal subtotal = 0;
            for (int i = 0; i < rentalBookIds.Count; i++)
            {
                int bookId = rentalBookIds[i];
                int days = rentalDays[i];

                for (int j = 0; j < bookIds.Count; j++)
                {
                    if (bookIds[j] == bookId)
                    {
                        decimal cost = bookPrices[j] * days;
                        Console.WriteLine($"- {bookTitles[j]}: {days} days @ {bookPrices[j]:C} = {cost:C}");
                        subtotal += cost;
                        break;
                    }
                }
            }

            Console.WriteLine($"Subtotal: {subtotal:C}");

            // Time-based discount
            decimal timeDiscount = 0;
            DateTime now = DateTime.Now;
            if (now.DayOfWeek >= DayOfWeek.Monday && now.DayOfWeek <= DayOfWeek.Friday && now.Hour < 10)
            {
                timeDiscount = subtotal * 0.10M;
                Console.WriteLine("Time-based discount applied: 10%");
            }

            // Coupons earned
            int newCoupons = rentalBookIds.Count / 3;
            couponsEarned += newCoupons;
            if (newCoupons > 0)
            {
                Console.WriteLine($"Coupons earned: {newCoupons}");
            }

            // NEW: Apply coupon discount
            decimal couponDiscount = couponsEarned * 10.0M; // R10 off per coupon
            if (couponDiscount > 0)
            {
                Console.WriteLine($"Coupon discount applied: {couponDiscount:C}");
            }

            // Magical Bonuses
            int bonusCount = rentalBookIds.Count / 5;
            if (bonusCount > 0)
            {
                Console.WriteLine("Magical bonuses awarded:");
                for (int i = 0; i < bonusCount; i++)
                {
                    bool foundMagical = false;
                    while (!foundMagical && bookTitles.Count > 0)
                    {
                        int randomIndex = rnd.Next(bookTitles.Count);
                        if (bookIsMagical[randomIndex])
                        {
                            Console.WriteLine($"* {bookTitles[randomIndex]}");
                            foundMagical = true;
                        }
                    }
                }
            }

            decimal total = subtotal - timeDiscount - couponDiscount;
            if (total < 0) total = 0;
            Console.WriteLine($"Total after discounts: {total:C}");
            Console.WriteLine($"Total coupons: {couponsEarned}");

            rentalBookIds.Clear();
            rentalDays.Clear();
            Console.WriteLine("Cart has been reset.");
        }
    }
}
