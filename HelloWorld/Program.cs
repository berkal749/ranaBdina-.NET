using System;
using System.Runtime.InteropServices; // gives access to basic features like Console

namespace MyFirstApp  // optional but good practice
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("enter the number to get the table");
            int number = Convert.ToInt32(Console.ReadLine());
            
            for(int i=1;i<=10 ;i++)
            {
                Console.WriteLine("{0}*{1}={2}", number, i, number * i); 


            }
        }
    }
}
