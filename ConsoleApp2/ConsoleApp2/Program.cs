using Microsoft.VisualBasic;
using System.Runtime.InteropServices;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            string input = Console.ReadLine();
            int year = int.Parse(input);
            if (((year % 4) == 0) && ((year % 100) != 0))
                Console.WriteLine("Leap year");
            if (year % 400 ==0)
                Console.WriteLine("Leap year");
        }
    }
}