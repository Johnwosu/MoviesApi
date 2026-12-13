using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using MoviesApi.DTOs;

namespace MoviesApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IDbConnection _db;

    // Constructor receives the database connection.
    public MoviesController(IDbConnection db)
    {
        _db = db;
    }

    // ==========================================
    // GET ALL MOVIES
    // GET: api/movies
    // ==========================================

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Movie>>> GetAll()
    {
        // Retrieve all movies and calculate the average
        // rating from published critic reviews.

        var sql = """
            SELECT
                m.*,
                (
                    SELECT CAST(
                        AVG(CAST(cr.Rating AS decimal(10, 2)))
                        AS decimal(4, 2)
                    )
                    FROM CriticReviews cr
                    WHERE cr.MovieId = m.Id
                        AND cr.IsPublished = 1
                ) AS AverageCriticScore
            FROM Movies m
            ORDER BY m.TheaterReleaseDate DESC
            """;

        // Execute the SQL query using Dapper.
        var movies =
            await _db.QueryAsync<Movie>(sql);

        // Return all movies as JSON.
        return Ok(movies);
    }

    // ==========================================
    // GET MOVIE BY ID
    // GET: api/movies/2
    // ==========================================

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MovieDetails>> GetById(int id)
    {
        // Retrieve the movie matching the supplied ID.
        var movieSql = """
            SELECT *
            FROM Movies
            WHERE Id = @Id
            """;

        var movie =
            await _db.QuerySingleOrDefaultAsync<MovieDetails>(
                movieSql,
                new { Id = id });

        // Return HTTP 404 if the movie does not exist.
        if (movie == null)
        {
            return NotFound();
        }

        // Retrieve only published reviews for this movie.
        // Match CreatedBy with UserSnapshot.UserId
        // to retrieve the critic's name.

        var reviewSql = """
            SELECT
                cr.Id,
                cr.MovieId,
                cr.Rating,
                cr.Description,
                cr.IsPublished,
                cr.CreatedDate,
                COALESCE(u.Name, '') AS ReviewerName
            FROM CriticReviews cr
            LEFT JOIN UserSnapshot u
                ON cr.CreatedBy = u.UserId
            WHERE cr.MovieId = @Id
                AND cr.IsPublished = 1
            ORDER BY cr.CreatedDate DESC
            """;

        // Execute the review query using Dapper.
        var reviews =
            await _db.QueryAsync<Review>(
                reviewSql,
                new { Id = id });

        // Attach the published reviews to the movie.
        movie.Reviews = reviews.ToList();

        // Return the movie and its published reviews.
        return Ok(movie);
    }
}