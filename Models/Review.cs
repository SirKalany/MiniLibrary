namespace DotNetBasics.Models;

// Record, a lightweight immutable data type (C# 9+)
// Records are perfect for data containers: they auto-generate Equals, GetHashCode, ToString
public record Review
{
    public string ReviewerName { get; init; }
    public int Rating { get; init; }        // 1 to 5
    public string Comment { get; init; }
    public DateTime PostedAt { get; init; }

    // Constructor with validation logic
    public Review(string reviewerName, int rating, string comment)
    {
        // Guard clause, reject bad input early
        if (rating < 1 || rating > 5)
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");

        if (string.IsNullOrWhiteSpace(reviewerName))
            throw new ArgumentException("Reviewer name cannot be empty.", nameof(reviewerName));

        ReviewerName = reviewerName.Trim();
        Rating = rating;
        Comment = comment.Trim();
        PostedAt = DateTime.Now;
    }

    // Computed property, renders stars from the numeric rating
    public string Stars => new string('★', Rating) + new string('☆', 5 - Rating);

    public void Display()
    {
        Console.WriteLine($"  {Stars} by {ReviewerName} ({PostedAt:dd MMM yyyy})");
        if (!string.IsNullOrWhiteSpace(Comment))
            Console.WriteLine($"    \"{Comment}\"");
    }
}
