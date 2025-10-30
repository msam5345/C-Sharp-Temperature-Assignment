//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;

class TemperatureConverter
{
    static void Main()
    {
        char choiceContinue;

        do
        {
            Console.WriteLine("Choose the temperature scale to convert from:");
            Console.WriteLine("1. Celsius");
            Console.WriteLine("2. Fahrenheit");
            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.Write("\nEnter the temperature in Celsius: ");
                double celsius = double.Parse(Console.ReadLine());
                double fahrenheit = (celsius * 9 / 5) + 32;
                Console.WriteLine($"\n{celsius}°C is equal to {fahrenheit}°F.\n");
            }
            else if (choice == 2)
            {
                Console.Write("\nEnter the temperature in Fahrenheit: ");
                double fahrenheit = double.Parse(Console.ReadLine());
                double celsius = (fahrenheit - 32) * 5 / 9;
                Console.WriteLine($"\n{fahrenheit}°F is equal to {celsius}°C.\n");
            }
            else
            {
                Console.WriteLine("\nInvalid choice! Please select 1 or 2.\n");
            }

            Console.Write("Do you want to convert another temperature? (Y/N): ");
            choiceContinue = char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine("\n");

        } while (choiceContinue == 'Y');

        Console.WriteLine("Thank you for using the temperature converter!");
    }
}



