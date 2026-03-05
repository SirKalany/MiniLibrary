// 📌 CONCEPT: Top-level statements (no class/Main boilerplate needed in C# 9+)
// 📌 CONCEPT: 'using' — imports a namespace so you don't need full type names
using DotNetBasics.Models;
using DotNetBasics.Services;

Console.WriteLine("╔══════════════════════════════════╗");
Console.WriteLine("║    📚 .NET Basics — Library App   ║");
Console.WriteLine("╚══════════════════════════════════╝");
Console.WriteLine();

// 📌 CONCEPT: Instantiating a class with 'new'
var library = new LibraryService();

// Seed some books
Console.WriteLine("── Seeding library...");
library.AddBook("Dune",                    "Frank Herbert",   Genre.Fiction,    1965);
library.AddBook("A Brief History of Time", "Stephen Hawking", Genre.Science,    1988);
library.AddBook("Sapiens",                 "Yuval Harari",    Genre.History,    2011);
library.AddBook("The Hobbit",              "J.R.R. Tolkien",  Genre.Fantasy,    1937);
library.AddBook("Clean Code",              "Robert Martin",   Genre.NonFiction, 2008);
library.AddBook("The Martian",             "Andy Weir",       Genre.Science,    2011);

// 📌 CONCEPT: Interactive loop
bool running = true;
while (running)
{
    Console.WriteLine();
    Console.WriteLine("─── Menu ───────────────────────────");
    Console.WriteLine("  1. List all books");
    Console.WriteLine("  2. Search by genre");
    Console.WriteLine("  3. Check out a book");
    Console.WriteLine("  4. Return a book");
    Console.WriteLine("  5. Show stats");
    Console.WriteLine("  6. Exit");
    Console.Write("Choose: ");

    // 📌 CONCEPT: Reading user input
    string? input = Console.ReadLine();

    Console.WriteLine();

    // 📌 CONCEPT: Switch expression (modern C# pattern)
    switch (input)
    {
        case "1":
            Console.WriteLine("── All Books ──");
            library.ListAllBooks();
            break;

        case "2":
            Console.Write("Enter genre (Fiction/NonFiction/Science/History/Fantasy): ");
            string? genreInput = Console.ReadLine();

            // 📌 CONCEPT: Enum.TryParse — safely parse user input
            if (Enum.TryParse<Genre>(genreInput, ignoreCase: true, out Genre selectedGenre))
            {
                Console.WriteLine($"── {selectedGenre} Books ──");
                library.SearchByGenre(selectedGenre);
            }
            else
            {
                Console.WriteLine("  ⚠️  Invalid genre.");
            }
            break;

        case "3":
            Console.Write("Enter book ID to check out: ");
            // 📌 CONCEPT: int.TryParse — safe integer parsing
            if (int.TryParse(Console.ReadLine(), out int checkOutId))
                library.CheckOutBook(checkOutId);
            else
                Console.WriteLine("  ⚠️  Please enter a valid number.");
            break;

        case "4":
            Console.Write("Enter book ID to return: ");
            if (int.TryParse(Console.ReadLine(), out int returnId))
                library.ReturnBook(returnId);
            else
                Console.WriteLine("  ⚠️  Please enter a valid number.");
            break;

        case "5":
            Console.WriteLine("── Library Stats ──");
            library.ShowStats();
            break;

        case "6":
            running = false;
            Console.WriteLine("  Goodbye! 👋");
            break;

        default:
            Console.WriteLine("  ⚠️  Unknown option, try 1–6.");
            break;
    }
}
