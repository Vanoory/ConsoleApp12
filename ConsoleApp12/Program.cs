using DictionaryApp.Services;
using System;

namespace DictionaryApp
{
    class Program
    {
        static void Main()
        {
            DictionaryService service = new DictionaryService();

            while (true)
            {
                Console.WriteLine("\n--- MAIN MENU ---");
                Console.WriteLine("1. Create dictionary");
                Console.WriteLine("2. Add word");
                Console.WriteLine("3. Replace word");
                Console.WriteLine("4. Replace translation");
                Console.WriteLine("5. Delete word");
                Console.WriteLine("6. Delete translation");
                Console.WriteLine("7. Find word");
                Console.WriteLine("8. Export word");
                Console.WriteLine("0. Exit");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Dictionary name: ");
                        service.CreateDictionary(Console.ReadLine());
                        break;

                    case "2":
                        Console.Write("Word: ");
                        string word = Console.ReadLine();
                        Console.Write("Translation: ");
                        string tr = Console.ReadLine();
                        service.AddWord(word, tr);
                        break;

                    case "3":
                        Console.Write("Old word: ");
                        string oldW = Console.ReadLine();
                        Console.Write("New word: ");
                        string newW = Console.ReadLine();
                        service.ReplaceWord(oldW, newW);
                        break;

                    case "4":
                        Console.Write("Word: ");
                        string w = Console.ReadLine();
                        Console.Write("Old translation: ");
                        string oldT = Console.ReadLine();
                        Console.Write("New translation: ");
                        string newT = Console.ReadLine();
                        service.ReplaceTranslation(w, oldT, newT);
                        break;

                    case "5":
                        Console.Write("Word: ");
                        service.DeleteWord(Console.ReadLine());
                        break;

                    case "6":
                        Console.Write("Word: ");
                        string dw = Console.ReadLine();
                        Console.Write("Translation: ");
                        string dt = Console.ReadLine();
                        service.DeleteTranslation(dw, dt);
                        break;

                    case "7":
                        Console.Write("Word: ");
                        service.FindWord(Console.ReadLine());
                        break;

                    case "8":
                        Console.Write("Word: ");
                        service.ExportWord(Console.ReadLine());
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}
