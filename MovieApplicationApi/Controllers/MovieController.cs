using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace MovieApplicationApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class MovieController : ControllerBase
    {
        private string CurrentUser => User.FindFirst(ClaimTypes.NameIdentifier)!.Value;

        [HttpGet]
        public ActionResult<IList<Movie>> GetUserMovies()
        {
            if (!Movie.UserMovies.TryGetValue(CurrentUser, out var movies))
                return NotFound();

            return Ok(movies);
        }

        [HttpGet("{id}")]
        public ActionResult<Movie> GetMovie(int id)
        {
            if (!Movie.UserMovies.TryGetValue(CurrentUser, out var movies))
                return NotFound();

            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie is null)
                return NotFound();

            return Ok(movie);
        }

        [HttpPost]
        public ActionResult<Movie> AddMovie(MovieInputModel model)
        {
            if (!Movie.UserMovies.TryGetValue(CurrentUser, out var movies))
                return NotFound();

            var newId = movies.Count == 0 ? 1 : movies.Max(m => m.Id) + 1;
            var newMovie = new Movie(newId, model.Title, model.Year.Value, false);

            movies.Add(newMovie);
            return Ok(newMovie);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateMovie(int id, MovieUpdateModel model)
        {
            if (!Movie.UserMovies.TryGetValue(CurrentUser, out var movies))
                return NotFound();

            var movieIndex = movies.ToList().FindIndex(m => m.Id == id);
            if (movieIndex == -1)
                return NotFound();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedMovie = new Movie(id, model.Title, model.Year!.Value, model.Watched);

            movies[movieIndex] = updatedMovie;

            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteMovie(int id)
        {
            if (!Movie.UserMovies.TryGetValue(CurrentUser, out var movies))
                return NotFound();

            var movie = movies.FirstOrDefault(m => m.Id == id);

            if (movie is null)
                return NotFound();

            movies.Remove(movie);

            return Ok();
        }

        [HttpPut("{id}/watched")]
        public ActionResult MarkWatched(int id)
        {
            if (!Movie.UserMovies.TryGetValue(CurrentUser, out var movies))
                return NotFound();

            var movieIndex = movies.ToList().FindIndex(m => m.Id == id);
            if (movieIndex == -1)
                return NotFound();

            var movie = movies[movieIndex];

            var updatedMovie = movie with { Watched = true };

            movies[movieIndex] = updatedMovie;

            return Ok();
        }
    }
}

public class MovieInputModel
{
    [Required]
    [StringLength(50)]
    public string Title { get; set; } = default!;

    [Required]
    [ReleaseYearRange]
    public int? Year { get; set; }
}

public class MovieUpdateModel
{
    [Required]
    [StringLength(50)]
    public string Title { get; set; } = default!;

    [Required]
    [ReleaseYearRange]
    public int? Year { get; set; }

    public bool Watched { get; set; }
}

public record Movie(int Id, string Title, int Year, bool Watched)
{
    public static IDictionary<string, IList<Movie>> UserMovies = new Dictionary<string, IList<Movie>>
    {
        ["marcin"] = [
            new Movie(1, "The Shawshank Redemption", 1994, true),
            new Movie(2, "Inception", 2010, false),
            new Movie(3, "Interstellar", 2014, false),
            new Movie(4, "The Matrix", 1999, true),
            new Movie(5, "Parasite", 2019, false)
        ],
        ["james"] = [
            new Movie(1, "Dr. No", 1962, true),
            new Movie(2, "Goldfinger", 1964, true),
            new Movie(3, "Casino Royale", 2006, false),
            new Movie(4, "Skyfall", 2012, false),
            new Movie(5, "No Time to Die", 2021, false)
        ],
        ["mike"] = [
            new Movie(1, "Rocky", 1976, true),
            new Movie(2, "Raging Bull", 1980, true),
            new Movie(3, "Cinderella Man", 2005, false),
            new Movie(4, "The Fighter", 2010, false),
            new Movie(5, "Creed", 2015, false)
        ]
    };
}


public class ReleaseYearRangeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return new ValidationResult("Release year is required.");

        if (value is not int year)
            return new ValidationResult("Invalid release year format.");

        const int min = 1900;
        var max = DateTime.UtcNow.Year + 2;

        if (year < min || year > max)
            return new ValidationResult($"Release year must be between {min} and {max}.");

        return ValidationResult.Success;
    }
}