using System;
using System.Collections.Generic;

namespace Bloggen_Odia_2025HT
{
    class Program
    {
        static void Main(string[] args)
        {
            bool runBlog = true;
            List<string[]> blogEntries = new List<string[]>(); // List storing title + text pairs
            int searchCount = 0;

            while (runBlog) // Main loop
            {
                Console.Clear();
                Console.WriteLine("Welcome to the Blog!\n\nMenu:\n");
                Console.WriteLine("(1) Input\n(2) Output\n(3) Search\n(4) Exit\n");
                Console.WriteLine("Choose an option (1-4):");

                Int32.TryParse(Console.ReadLine(), out int menuChoice);

                switch (menuChoice)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine($"You chose option {menuChoice}.");
                        string[] entry = new string[2]; // Title + text
                        Console.WriteLine("\nEnter the title: ");
                        entry[0] = Console.ReadLine();
                        Console.WriteLine("\nEnter the text: ");
                        entry[1] = Console.ReadLine();
                        blogEntries.Add(entry); // Add entry to list
                        Console.WriteLine("Your entry has been saved! Press Enter to return.");
                        Console.ReadLine();
                        break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine($"You chose option {menuChoice}.");
                        if (blogEntries.Count == 0)
                        {
                            Console.WriteLine("No entries available.");
                        }
                        else
                        {
                            Console.WriteLine("Entries:\n---------------------------------");
                            for (int i = 0; i < blogEntries.Count; i++)
                            {
                                Console.WriteLine($"Entry {i + 1}");
                                Console.WriteLine($"Title: {blogEntries[i][0]}");
                                Console.WriteLine($"Text: {blogEntries[i][1]}");
                                Console.WriteLine("---------------------------------");
                            }
                        }
                        Console.WriteLine("Press Enter to return.");
                        Console.ReadLine();
                        break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine($"You chose option {menuChoice}.");
                        bool searching = true;

                        while (searching)
                        {
                            ShowSearchCount(searchCount);
                            Console.WriteLine("Choose (1) Search or (2) Exit search:");
                            Int32.TryParse(Console.ReadLine(), out int searchChoice);

                            if (searchChoice == 1)
                            {
                                bool found = false;
                                Console.WriteLine("Enter the title to search:");
                                string searchTitle = Console.ReadLine().ToUpper();

                                for (int i = 0; i < blogEntries.Count; i++)
                                {
                                    if (searchTitle == blogEntries[i][0].ToUpper())
                                    {
                                        Console.WriteLine($"Found: {blogEntries[i][0]} in entry {i + 1}");
                                        found = true;
                                    }
                                }

                                if (!found)
                                    Console.WriteLine("No match found, try again.");

                                searchCount++;
                            }
                            else if (searchChoice == 2)
                            {
                                Console.WriteLine("Exiting search.");
                                searching = false;
                            }
                            else
                            {
                                Console.WriteLine("Invalid input. Choose 1 or 2.");
                            }
                        }
                        Console.WriteLine("Press Enter to return.");
                        Console.ReadLine();
                        break;

                    case 4:
                        Console.Clear();
                        Console.WriteLine($"You chose option {menuChoice}.");
                        Console.WriteLine("Goodbye! Blog is closing.");
                        runBlog = false;
                        Console.WriteLine("Press any key to exit.");
                        break;
                }
            }
        }

        static void ShowSearchCount(int count)
        {
            if (count == 0)
                Console.WriteLine("No searches have been made yet.");
            else
                Console.WriteLine($"Search function used {count} times.");
        }
    }
}