using DotNetBasics.Models;

namespace DotNetBasics.Services;

// 📌 CONCEPT: A service class that encapsulates business logic
public class LibraryService
{
    // 📌 CONCEPT: Generic List<T> — a strongly-typed collection
    private readonly List<Book> _books = new();
    private int _nextId = 1;

    // 📌 CONCEPT: Method with parameters
    public void AddBook(string title, string author, Genre genre, int year)
    {
        var book = new Book(_nextId++, title, author, genre, year);
        _books.Add(book);
        Console.WriteLine($"  ✔ Added {book}");
    }

    // 📌 CONCEPT: LINQ — Language Integrated Query (like SQL for collections)
    public void ListAllBooks()
    {
        if (_books.Count == 0)
        {
            Console.WriteLine("  (no books in the library)");
            return;
        }

        // OrderBy is a LINQ method
        var sorted = _books.OrderBy(b => b.Author).ThenBy(b => b.Year);
        foreach (var book in sorted)
            book.Display(); // calls the interface method
    }

    // 📌 CONCEPT: Return type, nullable (Book?)
    public Book? FindById(int id)
    {
        // FirstOrDefault returns null if nothing matches
        return _books.FirstOrDefault(b => b.Id == id);
    }

    // 📌 CONCEPT: LINQ filtering with Where()
    public void SearchByGenre(Genre genre)
    {
        var results = _books.Where(b => b.Genre == genre).ToList();

        if (results.Count == 0)
        {
            Console.WriteLine($"  No books found in genre: {genre}");
            return;
        }

        Console.WriteLine($"  Found {results.Count} book(s) in {genre}:");
        results.ForEach(b => b.Display());
    }

    // 📌 CONCEPT: Exception handling with try/catch
    public void CheckOutBook(int id)
    {
        try
        {
            var book = FindById(id)
                ?? throw new InvalidOperationException($"Book with ID {id} not found.");

            if (!book.IsAvailable)
                throw new InvalidOperationException($"{book} is already checked out.");

            book.IsAvailable = false;
            Console.WriteLine($"  📖 You checked out {book}. Enjoy!");
        }
        catch (InvalidOperationException ex)
        {
            // Catching a specific exception type
            Console.WriteLine($"  ⚠️  Error: {ex.Message}");
        }
    }

    public void ReturnBook(int id)
    {
        var book = FindById(id);
        if (book == null)
        {
            Console.WriteLine($"  ⚠️  No book with ID {id}.");
            return;
        }

        if (book.IsAvailable)
        {
            Console.WriteLine($"  ⚠️  {book} wasn't checked out.");
            return;
        }

        book.IsAvailable = true;
        Console.WriteLine($"  ✔ Returned {book}. Thanks!");
    }

    // 📌 CONCEPT: LINQ aggregates — Count, Any, Average
    public void ShowStats()
    {
        int total = _books.Count;
        int available = _books.Count(b => b.IsAvailable);
        bool hasScifi = _books.Any(b => b.Genre == Genre.Science);

        // 📌 CONCEPT: String interpolation
        Console.WriteLine($"  Total books : {total}");
        Console.WriteLine($"  Available   : {available}");
        Console.WriteLine($"  Checked out : {total - available}");
        Console.WriteLine($"  Has Science : {hasScifi}");

        // 📌 CONCEPT: LINQ grouping
        var byGenre = _books
            .GroupBy(b => b.Genre)
            .Select(g => $"{g.Key}({g.Count()})");

        Console.WriteLine($"  By genre    : {string.Join(", ", byGenre)}");
    }
}
