using WebApp.Data.Entity;
using WebApp.Data;
using Dapper;
namespace WebApp.Services;


public interface IMovieService
{
    public Task<Movie> GetByIdAsync(int id);
    public Task<int> AddAsync(Movie movie);
    public Task<int> UpdateAsync(Movie movie);
    public Task DeleteAsync(int id);
}

public class MovieService : IMovieService
{
    
    private readonly IDbContext _context;

    public MovieService(IDbContext context)
    {
        _context = context;
    }
    public async Task<Movie> GetByIdAsync(int id)
    {
        var sql=@"Select * from Movies where Id = @Id";
        using var con = _context.newConnection();
        return await con.QueryFirstOrDefaultAsync<Movie>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(Movie movie)
    {

        string title = movie.Title;
        string genre = movie.Genre;
        int durationMin = movie.DurationMin;
        int releaseYear = movie.ReleaseYear;
        string ageRating = movie.AgeRating;
        
        var sql = @"Insert into Movies(title,genre,durationMin,releaseYear,ageRating) values(@Title,@Genre,@DurationMin,@ReleaseYear,@AgeRating)";
        using var con = _context.newConnection();
        return await con.ExecuteAsync(sql,movie);
    }

    public async Task<int> UpdateAsync(Movie movie)
    {
        int Id=movie.Id;
        string title = movie.Title;
        string genre = movie.Genre;
        int durationMin = movie.DurationMin;
        int releaseYear = movie.ReleaseYear;
        string ageRating = movie.AgeRating;
        var sql = @"Update Movies set Title = @title, Genre=@genre, DurationMin=@durationMin, ReleaseYear=@releaseYear, AgeRating=@ageRating where Id = @Id";
        using var con = _context.newConnection();
        return await con.ExecuteAsync(sql,movie);
    }

    public async Task DeleteAsync(int id)
    {
        int Id=id;
        var sql = @"Delete from Movies where Id = @Id";
        using var con = _context.newConnection().ExecuteAsync(sql,id); }
}