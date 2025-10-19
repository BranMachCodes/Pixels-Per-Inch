using System;

namespace Assignment2C
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Horizontal pixels: ");
            int Horizontal = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Vertical pixels: ");
            int Vertical = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Diagonal length in inches: ");
            float Diagonalinches = Convert.ToSingle(Console.ReadLine());
            float Diagonalpixels = Math.Sqrt(Horizontal^2 + Vertical^2);
            float PPI = Diagonalpixels / Diagonalinches;
           float officialPPI = Math.Floor(PPI);
            Console.WriteLine("Pixels per inch: " + officialPPI);
        }
    }
}
