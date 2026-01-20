using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Christopher Richard S. Lua
//ACTIVITY 5: Customize a User-Input Method
namespace Array_OOP
{
    class Program
    {
        static void Main(string[] args)
        {
         
            Countries[,] countries = new Countries[6,1];

            Console.WriteLine("=== Array Sorting Program ===\n");

            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"--- Enter details for Country {i + 1} ---");

                // Country Name
                string name;
                do
                {
                    Console.Write("Enter Country Name: ");
                    name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                        Console.WriteLine("Invalid input. Country Name cannot be empty.");
                } while (string.IsNullOrWhiteSpace(name));

                // City
                string city;
                do
                {
                    Console.Write("Enter City Name: ");
                    city = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(city))
                        Console.WriteLine("Invalid input. City cannot be empty.");
                } while (string.IsNullOrWhiteSpace(city));

                // Currency
                string currency;
                do
                {
                    Console.Write("Enter Currency: ");
                    currency = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(currency))
                        Console.WriteLine("Invalid input. Currency cannot be empty.");
                } while (string.IsNullOrWhiteSpace(currency));

                // Population (must be numeric)
                string population;
                do
                {
                    Console.Write("Enter Population (numbers only): ");
                    population = Console.ReadLine();
                    if (!long.TryParse(population, out _) || string.IsNullOrWhiteSpace(population))
                        Console.WriteLine("Invalid input. Population must be a number.");
                } while (!long.TryParse(population, out _) || string.IsNullOrWhiteSpace(population));

                // Store in array using constructor
                countries[i,0] = new Size(name, city, currency, population);
                Console.WriteLine(); // spacing
            }

            // Ask for sorting order
            char choice;
            do
            {
                Console.Write("Choose sorting order (A = Ascending, D = Descending): ");
                choice = char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine();
                if (choice != 'A' && choice != 'D')
                    Console.WriteLine("Invalid choice. Enter A or D.");
            } while (choice != 'A' && choice != 'D');

            // Sort array by Country Name
            List<Countries> list = new List<Countries>();

            for (int i = 0; i < countries.GetLength(0); i++)
            {
                for (int j = 0; j < countries.GetLength(1); j++)
                {
                    if (countries[i, j] != null)
                        list.Add(countries[i, j]);
                }
            }

            list.Sort((a, b) => string.Compare(a.CountryName, b.CountryName));

            if (choice == 'D')
                list.Reverse();

            // Display results
            Console.WriteLine("\n=== Sorted List of Countries ===");
            for (int i = 0; i < countries.Length; i++)
            {
                Console.Write($"[{i + 1}] ");
                countries[i,0].DisplayCountries();
            }

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}