namespace MoviesApi.DTOs;

public class Movie
{
    public int Id { get; set; }

    public int GenreId { get; set; }

    public int AudienceRatingId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Synopsis { get; set; } = string.Empty;

    public int RuntimeMinutes { get; set; }

    public DateTime TheaterReleaseDate { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    // Average rating from published critic reviews.
    public decimal? AverageCriticScore { get; set; }
}