namespace DotNetBasics.Models;

// 📌 CONCEPT: Interface — defines a contract any class can implement
public interface IDisplayable
{
    void Display();
}

// 📌 CONCEPT: Enum — a named set of constants
public enum Genre
{
    Fiction,
    NonFiction,
    Science,
    History,
    Fantasy
}

// 📌 CONCEPT: Class with Properties, Constructor, and Method
public class Book : IDisplayable
{
    // Auto-implemented properties (get/set)
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public Genre Genre { get; set; }
    public int Year { get; set; }
    public bool IsAvailable { get; set; }

    // 📌 CONCEPT: Constructor
    public Book(int id, string title, string author, Genre genre, int year)
    {
        Id = id;
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;
        IsAvailable = true; // default value
    }

    // 📌 CONCEPT: Implementing an interface method
    public void Display()
    {
        string status = IsAvailable ? "✅ Available" : "❌ Checked Out";
        Console.WriteLine($"  [{Id}] \"{Title}\" by {Author} ({Year}) — {Genre} — {status}");
    }

    // 📌 CONCEPT: Override ToString() from base class (object)
    public override string ToString() => $"\"{Title}\" by {Author}";
}
