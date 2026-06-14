using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace HelloWorld
{
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter year = ");
            int year = int.Parse(Console.ReadLine());

            if (year <= 0)
            {
                Console.WriteLine("Wrong year. It is not exist");
                return;
            }

            if (year % 400 == 0 || (year % 100 != 0 && year % 4 == 0))
            {
                Console.WriteLine("Year is VesoKosniy");
                
            }

            else
            {
                Console.WriteLine("Year is not VesoKosniy");
            }
            
        }
    }

}
