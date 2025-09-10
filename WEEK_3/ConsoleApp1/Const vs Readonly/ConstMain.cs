using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp1.Const_vs_Readonly
{
    internal class ConstMain
    {
        public static void constMain()
        {
              
            Console.Title = "Const vs ReadOnly Demo";

           Console.WriteLine("=== Const vs ReadOnly Demo ===");

            // Ask for AppName change attempt
            Console.WriteLine("\nEnter a new App Name to try changing constant : ");
            string userAppName = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(userAppName))
                Console.WriteLine($" Cannot change AppName from '{AppInfo.APP_NAME}' to '{userAppName}' because it is a const.");
            else
                Console.WriteLine($" No AppName entered, using default '{AppInfo.APP_NAME}'.");

            // Get readonly start time
            DateTime startTime;
            while (true)
            {
                Console.WriteLine("\nDo you want to enter a custom start time? (y/n): ", ConsoleColor.Yellow);
                string choice = Console.ReadLine()?.Trim().ToLower();

                if (choice == "n")
                {
                    startTime = DateTime.Now;
                    Console.WriteLine($" Using current time: {startTime:MM/dd/yyyy hh:mm tt}");
                    break;
                }
                else if (choice == "y")
                {
                    Console.WriteLine("Enter start time (MM/dd/yyyy hh:mm tt): ");
                    string dateInput = Console.ReadLine()?.Trim();

                    if (DateTime.TryParse(dateInput, out DateTime parsedTime))
                    {
                        if (parsedTime.Year < 1900 || parsedTime.Year > 2100)
                        {
                            Console.WriteLine("Year must be between 1900 and 2100. Try again.");
                            continue;
                        }

                        startTime = parsedTime;
                        Console.WriteLine($" Custom time accepted: {startTime:MM/dd/yyyy hh:mm tt}");
                        break;
                    }
                    else
                    {
                        Console.WriteLine(" Invalid date format. Please try again.");
                    }
                }
                else
                {
                    Console.WriteLine(" Please enter 'y' or 'n'.");
                }
            }


            // 3️⃣ Display final
            var app = new AppInfo(startTime);
            Console.WriteLine("\n=== Final Output ===");
            app.DisplayInfo();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

