using System;
using System.IO;

/*
PROJECT: Transpes Inventory System
DESCRIPTION: Console application that reads and displays 
             hardware and software inventory from a .dat file.
LANGUAGE: C#
AUTHOR: Gabriella Strutz
*/


class InventoryTranspes
{
    static void Main()
    {
        string inventoryFile = "inventory.dat";
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("=== TRANSPES INVENTORY MENU ===");
            Console.WriteLine("1 - Hardware Inventory");
            Console.WriteLine("2 - Software Inventory");
            Console.WriteLine("3 - Full Inventory (Hardware and Software)");
            Console.WriteLine("4 - Exit");
            Console.Write("\nSelect an option: ");
            string option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    ShowInventory(inventoryFile, "HARDWARE");
                    break;

                case "2":
                    ShowInventory(inventoryFile, "SOFTWARE");
                    break;

                case "3":
                    ShowFullInventory(inventoryFile);
                    break;

                case "4":
                    running = false;
                    Console.WriteLine("\n== Exiting program... Goodbye!! ==");
                    break;

                default:
                    Console.WriteLine("\nInvalid option! Press any key to try again.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    // Shows either hardware or software section
    static void ShowInventory(string path, string type)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("\n Inventory file not found!");
            Console.ReadKey();
            return;
        }

        Console.Clear();
        Console.WriteLine($"===== {type} INVENTORY =====\n");

        bool inSection = false;
        foreach (string line in File.ReadLines(path))
        {
            if (line.Trim().StartsWith($"[{type}]"))
            {
                inSection = true;
                continue;
            }

            if (line.Trim().StartsWith("[") && inSection)
                break;

            if (inSection && !string.IsNullOrWhiteSpace(line))
                Console.WriteLine(line);
        }

        Console.WriteLine("\n==========================================");
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey();
    }

    // Shows full inventory file
    static void ShowFullInventory(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("\nInventory file not found!");
            Console.ReadKey();
            return;
        }

        Console.Clear();
        Console.WriteLine("== FULL INVENTORY ==\n");
        Console.WriteLine(File.ReadAllText(path));
        Console.WriteLine("\n==========================================");
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey();
    }
}
