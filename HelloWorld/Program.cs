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
            Console.Write("Enter your score: ");
            int score = int.Parse(Console.ReadLine());

            if (score < 0 || score > 100)
            {
                score = 0;
            }

            else if (score >= 90)
            {
                Console.WriteLine("Excelent");
            }
            else if (score >= 75)
            {
                Console.WriteLine("almost Excelent");
            }
            else if (score >= 60)
            {
                Console.WriteLine("very almost Excelent");
            }
            else if (score >= 0)
            {
                Console.WriteLine("not Excelent");
            }

            Console.WriteLine("score = " + score);
        }
    }

}
