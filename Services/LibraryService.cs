using DotNetBasics.Models;

namespace DotNetBasics.Services;

// A service class that encapsulates business logic
public class LibraryService
{
    // Generic List<T> — a strongly-typed collection
    private readonly List<Book> _books = new();
    private int _nextId = 1;

    // Method with parameters
    public void AddBook(string title, string author, Genre genre, int year)
    {
        var book = new Book(_nextId++, title, author, genre, year);
        _books.Add(book);
        Console.WriteLine($"  ✔ Added {book}");
    }

    // LINQ — Language Integrated Query (like SQL for collections)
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

    // Return type, nullable (Book?)
    public Book? FindById(int id)
    {
        // FirstOrDefault returns null if nothing matches
        return _books.FirstOrDefault(b => b.Id == id);
    }

    // LINQ filtering with Where()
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

    // Exception handling with try/catch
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

    // LINQ aggregates — Count, Any, Average
    public void ShowStats()
    {
        int total = _books.Count;
        int available = _books.Count(b => b.IsAvailable);
        bool hasScifi = _books.Any(b => b.Genre == Genre.Science);

        // String interpolation
        Console.WriteLine($"  Total books : {total}");
        Console.WriteLine($"  Available   : {available}");
        Console.WriteLine($"  Checked out : {total - available}");
        Console.WriteLine($"  Has Science : {hasScifi}");

        // LINQ grouping
        var byGenre = _books
            .GroupBy(b => b.Genre)
            .Select(g => $"{g.Key}({g.Count()})");

        Console.WriteLine($"  By genre    : {string.Join(", ", byGenre)}");

        // LINQ chaining + nullable filtering with Where(b => b.AverageRating != null)
        var topRated = _books
            .Where(b => b.AverageRating != null)
            .OrderByDescending(b => b.AverageRating)
            .FirstOrDefault();

        if (topRated != null)
            Console.WriteLine($"  Top rated   : {topRated} ⭐ {topRated.AverageRating:F1}");
        else
            Console.WriteLine($"  Top rated   : (no reviews yet)");
    }

    // Method that finds a book and mutates its Reviews collection
    public void AddReview(int bookId, string reviewerName, int rating, string comment)
    {
        var book = FindById(bookId);
        if (book == null)
        {
            Console.WriteLine($"  ⚠️  No book with ID {bookId}.");
            return;
        }

        try
        {
            // Review constructor will throw if rating is out of range
            var review = new Review(reviewerName, rating, comment);
            book.Reviews.Add(review);
            Console.WriteLine($"  ✔ Review added for {book} — {review.Stars}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"  ⚠️  {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"  ⚠️  {ex.Message}");
        }
    }

    // Show all reviews for a given book
    public void ShowReviews(int bookId)
    {
        var book = FindById(bookId);
        if (book == null)
        {
            Console.WriteLine($"  ⚠️  No book with ID {bookId}.");
            return;
        }

        Console.WriteLine($"  Reviews for {book}:");

        if (book.Reviews.Count == 0)
        {
            Console.WriteLine("  (no reviews yet)");
            return;
        }

        // 📌 CONCEPT: LINQ ordering on a nested list
        foreach (var review in book.Reviews.OrderByDescending(r => r.Rating))
            review.Display();

        Console.WriteLine($"  ─────────────────────────────────");
        Console.WriteLine($"  Average: ⭐ {book.AverageRating:F1} / 5.0");
    }

    // Returning a sorted list, useful pattern for reporting
    public void ShowTopRated(int count = 3)
    {
        // LINQ chaining, filter, sort, take N
        var top = _books
            .Where(b => b.Reviews.Count > 0)
            .OrderByDescending(b => b.AverageRating)
            .ThenByDescending(b => b.Reviews.Count)  // tiebreak: more reviews wins
            .Take(count)
            .ToList();

        if (top.Count == 0)
        {
            Console.WriteLine("  No reviewed books yet.");
            return;
        }

        Console.WriteLine($"  Top {top.Count} rated book(s):");
        foreach (var (book, i) in top.Select((b, i) => (b, i)))
            Console.WriteLine($"  #{i + 1} ⭐ {book.AverageRating:F1} — {book}  ({book.Reviews.Count} review{(book.Reviews.Count == 1 ? "" : "s")})");
    }
}