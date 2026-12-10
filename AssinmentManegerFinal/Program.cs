using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
namespace AssinmentManegerFinal
{
public class Program
{
    static void Main()
    {
        
        if (!File.Exists("assinments.txt"))
        {
            File.WriteAllText("assinments.txt", "");
        }
        StartMenu();
    }

    static void StartMenu()
    {
        while (true)
        {
            Console.WriteLine("\nWelcome to the Assignment List App!");
            Console.WriteLine("Please select an option:");
            Console.WriteLine("1. Add a new assignment");
            Console.WriteLine("2. View all assignments");
            Console.WriteLine("3. Exit");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                AddAssinment();
            }
            else if (choice == "2")
            {
                OrderAssinments();
            }
            else if (choice == "3")
            {
                Console.WriteLine("Exiting the application. Goodbye!");
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
    }

    static void AddAssinment()
    {
        while (true)
        {
            Console.WriteLine("Enter the name of the assignment:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter the due date of the assignment (MM-DD):");
            string dueDate = Console.ReadLine();

            File.AppendAllText("assinments.txt", $"{name} - Due: {dueDate}\n");
            Console.WriteLine("Assignment added successfully!");

            Console.WriteLine("Add another assignment? (y/n)");
            string addAnother = Console.ReadLine();

            if (addAnother?.ToLower() == "n")
            {
                Console.WriteLine("Returning to menu.");
                break;
            }
            else if (addAnother?.ToLower() != "y")
            {
                Console.WriteLine("Invalid choice. Returning to menu.");
                break;
            }
        }
    }

    static void OrderAssinments()
    {
        while (true)
        {
            Console.WriteLine("\nWhat order would you like to view the assignments in?");
            Console.WriteLine("1. Entered Order");
            Console.WriteLine("2. Alphabetical Order");
            Console.WriteLine("3. Due Date Order");
            Console.WriteLine("0. Exit");

            string choice = Console.ReadLine();

            if (choice == "0")
            {
                Console.WriteLine("Returning to menu.");
                break;
            }

            // Read all non-empty lines
            string[] lines = File.ReadAllLines("assinments.txt")
                                 .Where(l => !string.IsNullOrWhiteSpace(l))
                                 .ToArray();

            if (lines.Length == 0)
            {
                Console.WriteLine("No assignments found.");
                continue;
            }

            if (choice == "1")
            {
                Console.WriteLine("\nAssignments in entered order:");
                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
            }
            else if (choice == "2")
            {
                Array.Sort(lines);
                Console.WriteLine("\nAssignments in alphabetical order:");
                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
            }
            else if (choice == "3")
            {
                // Split by " - Due: " so multi-word names stay together, then parse as real dates
                var sortedByDate = lines.OrderBy(line =>
                {
                    string dateText = line.Split(" - Due: ")[1].Trim();
                    // Accepts both "MM-dd" (09-05) and "M-d" (9-5)
                    return DateTime.ParseExact(dateText, new[] { "MM-dd", "M-d" }, CultureInfo.InvariantCulture, DateTimeStyles.None);
                });

                Console.WriteLine("\nAssignments ordered by due date:");
                foreach (string line in sortedByDate)
                {
                    Console.WriteLine(line);
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
    }
}
}