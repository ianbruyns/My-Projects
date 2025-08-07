using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string name = "";
            //int result = 0;

            //Console.WriteLine("what is your name: ");
            //name = Console.ReadLine();

            //Console.WriteLine("What is your result: ");
            //result = int.Parse(Console.ReadLine());

            //Console.WriteLine(name.Substring(2));
            //Console.WriteLine(name.IndexOf('a'));
            //string newname = name.Remove(2);

            //Console.WriteLine($"Your old name is {name} your new name is {newname}");

            //bool test1 = !(7 == 7);
            //bool test2 = !(7 > 3);
            //bool test3 = !(8 < 4);
            //Console.WriteLine(test1);
            //Console.WriteLine(test2);
            //Console.WriteLine(test3);

            //int age = 0;
            //bool criminalRecord = false,
            //    medicalClearance = true,
            //    passedLearnerTest = true,
            //    eligable = false;
            //string answer = "", answer2 = "", answer3 = "";

            //Console.WriteLine("What is your age: ");
            //age = Convert.ToInt32(Console.ReadLine());


            //Console.WriteLine("Criminal Record(Y/N): ");
            //answer = Console.ReadLine();
            //if (answer == "Y")
            //{
            //    criminalRecord = true;
            //    Console.WriteLine("Crinimal record is set to true.");
            //}
            //else
            //{
            //    criminalRecord = false;
            //    Console.WriteLine("Crinimal record is set to false.");
            //}
            //Console.WriteLine("Learner test passed(Y/N): ");
            //answer2 = Console.ReadLine();
            //if (answer2 == "Y")
            //{
            //    passedLearnerTest = true;
            //    Console.WriteLine("Learenertest set to true");

            //}
            //else
            //{

            //    passedLearnerTest = false;
            //    Console.WriteLine("Learners test set to false");
            //}
            //Console.WriteLine("Medical Clearance(Y/N): ");
            //answer3 = Console.ReadLine();
            //if (answer3 == "Y")
            //{
            //    medicalClearance = true;
            //    Console.WriteLine("Medical clearance set to true");
            //}

            //eligable = age > 18 && criminalRecord == false;
            //Console.WriteLine(eligable);

            //YOU WALK DOWN A STREET just after sunset.The air is thick with a smell of rain and oil.
            //A dark figure approaches slowly   
            //What do you do

            //1. Keep walking straight past them
            //2.Cross the street to the other side.
            //3.Casually take out a knife

            //if you choose 1.Keep walking straight passed them:
            //You steady your breath and keep your pace, pretending not to notice.
            //As ypu draw closer, the figure tilts its head , whatching you with unreadable intent.

            //If you choose 2. Cross the street to the other side.
            //You step in wet tarmac and cross to the other sidewalk.
            //The figure stops walking. You realise they're still whatching you. They reach into their coat.

            //If you choose3. Causlly takes out a knife:
            //You reach into your pocket and let the cold steel glint in the streetlight.
            //The figure stops walking and raise their hands slowly.

            //string answer = "";

            //Console.WriteLine("YOU WALK DOWN A STREET just after sunset.The air is thick with a smell of rain and oil.A dark figure approaches slowly.What do you do");
            //Console.WriteLine("  1. Keep walking straight past them\r\n  2.Cross the street to the other side.\r\n  3.Casually take out a knife");
            //answer = Console.ReadLine();

            //if (answer == "1")
            //{

            //    Console.WriteLine("You steady your breath and keep your pace, pretending not to notice.\r\nAs ypu draw closer, the figure tilts its head , whatching you with unreadable intent.");

            //}
            //else if (answer == "2")
            //{

            //    Console.WriteLine("You step in wet tarmac and cross to the other sidewalk.\r\nThe figure stops walking. You realise they're still whatching you. They reach into their coat.");

            //}
            //else if (answer == "3") {

            //    Console.WriteLine("You reach into your pocket and let the cold steel glint in the streetlight.\r\nThe figure stops walking and raise their hands slowly.");
            //}
            //else
            //{
            //    Console.WriteLine("INVALID");
            //}


    
            Console.WriteLine("ENTER password");
            string password = Console.ReadLine();

            if (password.Contains("!") && password.Length >5 && password.Length <10 && password[3] == '5')    
            {
                Console.WriteLine("Pasword is correct");
            }
            else
            {
                Console.WriteLine("Error");
            }
            



        }

    }
}