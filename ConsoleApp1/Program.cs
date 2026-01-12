using MyXUnitApp.Tests;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Runtime.CompilerServices;

namespace MyXUnitApp.Tests
{
   public class Program
    {
       public static void Main(string[] args)
        {

            double result = 0;
            double value;
            string convertTo;

            Console.WriteLine("please, enter Value:");
            while (!double.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Invalid input. Please enter a numeric value:");
            }

            Console.WriteLine("Convert to  (enter 'kw' or 'hp'):");
            do
            {
                convertTo = Console.ReadLine().ToLower();
                if (convertTo != "kw" && convertTo != "hp")
                {
                    Console.WriteLine("Invalid input. Please enter 'kw' or 'hp':");
                }
            } while (convertTo != "kw" && convertTo != "hp");

            if (convertTo == "hp")
            {
                result = KwToHp(value);
                Console.WriteLine($"Converted value is: {result} hp.");
            }
            else
            {
                result = HpToKw(value);
                Console.WriteLine($"Converted value is: {result} kw.");

            }

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadLine();
        }
        public static double KwToHp(double kw)
        {
            return kw * 1.34102209;

        }
        public static double HpToKw(double hp)
        {
            return hp * 0.745699872;


        }

        public static double KwHpConverter(double inputKw, string v)
        {
            string mode = v.Trim().ToLower();

            return mode switch
            {
                "hp" => KwToHp(inputKw),
                "kw" => HpToKw(inputKw),
                _ => throw new ArgumentException("Invalid conversion mode. Use 'kw' or 'hp'.")
            };
        }
    }
}



