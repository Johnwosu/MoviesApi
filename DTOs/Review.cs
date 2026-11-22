namespace MoviesApi.DTOs;

public class Review
{
    public int Id { get; set; }

    public int MovieId { get; set; }

    public int Rating { get; set; }

    public string Description { get; set; } = string.Empty;

    public string ReviewerName { get; set; } = string.Empty;

    public bool IsPublished { get; set; }

    public DateTime CreatedDate { get; set; }
}