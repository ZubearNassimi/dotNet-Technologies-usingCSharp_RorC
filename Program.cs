using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week2_1_RorC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter customer type (R or C):");
            char customerType = Console.ReadLine().ToUpper()[0];
            
            Console.Write("Enter subtotal:");
            //Console.ReaLine() only takes strings. so we need to parse it
            double subtotal = double.Parse(Console.ReadLine());

            double discountedPercent = 0.0;

            switch (customerType) 
            {
                case 'R':
                    if (subtotal >= 250)
                        discountedPercent = 0.25;
                    else if (subtotal >= 100 && subtotal < 250)
                        discountedPercent = 0.1;
                    break;
                case 'C':
                    if (subtotal >= 250)
                        discountedPercent = 0.3;
                    else
                        discountedPercent = 0.2;
                    break;
                default:
                    Console.WriteLine("Invalid customer type. Try again");
                    break;
            }

            double discountedAmount = subtotal * discountedPercent;
            double total = subtotal - discountedAmount;

            Console.WriteLine("Discount Percent: " + discountedPercent.ToString("P1"));
            Console.WriteLine("Discount Amont: " + discountedAmount.ToString("C"));
            Console.WriteLine("Total: " + total.ToString("C"));

            Console.ReadLine();
        }
    }
}
