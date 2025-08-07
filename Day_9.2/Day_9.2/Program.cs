using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_9._2
{
    internal class Program
    {   static void BubbleSort(int[] numArray)
        {
            int temp = 0;
            for (int i = 0; i < numArray.Length; i++)
            {
                for (int j = 0;j<i;j++)
                {
                    if (numArray[j] > numArray[j + 1])
                    {
                        temp = numArray[j];
                        numArray[j] = numArray[j + 1];
                        numArray[j+1] = temp;
                    }
                }
            }
        }
        

        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] num = new int[8];
            for (int i = 0; i < num.Length; i++) { 
                
                num[i] = rnd.Next(1,21);
            
            }
            foreach (int num1 in num) {

                Console.WriteLine(num1);
                            
            }    
            BubbleSort(num);        
            

        }
    }
}
