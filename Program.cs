using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of diners: ");
            int dinerCount;
            while (!int.TryParse(Console.ReadLine(), out dinerCount) || dinerCount <= 0)
            {
                Console.Write("Invalid input. Enter a positive number: ");
            }

            decimal[] dinerTotals = new decimal[dinerCount];

            Console.Write("Enter number of menu items: ");
            int itemCount;
            while (!int.TryParse(Console.ReadLine(), out itemCount) || itemCount <= 0)
            {
                Console.Write("Invalid input. Enter a positive number: ");
            }

            for (int i = 0; i < itemCount; i++)
            {
                Console.WriteLine($"\nItem #{i + 1}");

                decimal price;
                Console.Write("Enter item price: ");
                while (!decimal.TryParse(Console.ReadLine(), out price) || price < 0)
                {
                    Console.Write("Invalid price. Enter price ≥ 0: ");
                }

                Console.Write("Is this item shared by all diners? (y/n): ");
                string shared = Console.ReadLine().Trim().ToLower();

                if (shared == "y")
                {
                    decimal splitPrice = price / dinerCount;
                    for (int j = 0; j < dinerCount; j++)
                    {
                        dinerTotals[j] += splitPrice;
                    }
                }
                else
                {
                    Console.Write("Enter diner number (1 to " + dinerCount + "): ");
                    int dinerNum;
                    while (!int.TryParse(Console.ReadLine(), out dinerNum) || dinerNum < 1 || dinerNum > dinerCount)
                    {
                        Console.Write("Invalid diner number. Try again: ");
                    }
                    dinerTotals[dinerNum - 1] += price;
                }
            }

            Console.Write("\nEnter service charge/tip percentage (e.g., 10 for 10%): ");
            decimal tipPercent;
            while (!decimal.TryParse(Console.ReadLine(), out tipPercent) || tipPercent < 0)
            {
                Console.Write("Invalid percentage. Enter ≥ 0: ");
            }

            Console.WriteLine("\n Per Diner Totals ");
            for (int i = 0; i < dinerCount; i++)
            {
                decimal tipAmount = dinerTotals[i] * (tipPercent / 100);
                decimal finalTotal = dinerTotals[i] + tipAmount;
                Console.WriteLine($"Diner #{i + 1}: Base = {dinerTotals[i]:C2}, Tip = {tipAmount:C2}, Total = {finalTotal:C2}");
            }
        }
    }
}
        