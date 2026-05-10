using System;

namespace PackageExpress
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Display the opening message
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            // 2. Prompt for and store package weight
            Console.WriteLine("Please enter the package weight:");
            int weight = Convert.ToInt32(Console.ReadLine());

            // 3. Check if weight is too heavy (greater than 50)
            if (weight > 50)
            {
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                // Program ends here if the condition is met
            }
            else
            {
                // 4, 5, 6. Prompt for and store package dimensions
                Console.WriteLine("Please enter the package width:");
                int width = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Please enter the package height:");
                int height = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Please enter the package length:");
                int length = Convert.ToInt32(Console.ReadLine());

                // 7. Check if total dimensions are too big (greater than 50)
                if ((width + height + length) > 50)
                {
                    Console.WriteLine("Package too big to be shipped via Package Express.");
                }
                else
                {
                    // 8 & 9. Calculate the quote
                    // Multiply dimensions together, multiply by weight, then divide by 100
                    decimal quote = ((decimal)width * height * length * weight) / 100;

                    // 10. Display the quote formatted as currency ($)
                    Console.WriteLine("Your estimated total for shipping this package is: $" + quote.ToString("0.00"));
                    Console.WriteLine("Thank you!");
                }
            }

            // Keep console window open for the user to see the result
            Console.ReadLine();
        }
    }
}