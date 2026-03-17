namespace DotNetBasics.Models;

// Interface, defines a contract any class can implement
public interface IDisplayable
{
    void Display();
}

// Enum, a named set of constants
public enum Genre
{
    Fiction,
    NonFiction,
    Science,
    History,
    Fantasy
}

// Class with Properties, Constructor, and Method
public class Book : IDisplayable
{
    // Auto-implemented properties (get/set)
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public Genre Genre { get; set; }
    public int Year { get; set; }
    public bool IsAvailable { get; set; }

    // Collection property, each book owns its reviews
    public List<Review> Reviews { get; set; } = new();

    // Computed, read-only property using LINQ
    public double? AverageRating => Reviews.Count == 0
        ? null                                      // null if no reviews yet
        : Reviews.Average(r => r.Rating);           // LINQ Average()

    // Constructor
    public Book(int id, string title, string author, Genre genre, int year)
    {
        Id = id;
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;
        IsAvailable = true; // default value
    }

    // Implementing an interface method
    public void Display()
    {
        string status = IsAvailable ? "✅ Available" : "❌ Checked Out";

        // Null-coalescing — show rating or "No ratings" if null
        string ratingStr = AverageRating.HasValue
            ? $"⭐ {AverageRating.Value:F1} ({Reviews.Count} review{(Reviews.Count == 1 ? "" : "s")})"
            : "⭐ No ratings";

        Console.WriteLine($"  [{Id}] \"{Title}\" by {Author} ({Year}) — {Genre} — {status} — {ratingStr}");
    }

    // Override ToString() from base class (object)
    public override string ToString() => $"\"{Title}\" by {Author}";
}