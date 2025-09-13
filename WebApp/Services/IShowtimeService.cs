using WebApp.Data.Entity;
using Dapper;
using WebApp.Data;
namespace WebApp.Services;

public interface IShowtimeService
{
    public Task<Showtime> GetByIdAsync(int id);
    public Task<int> AddAsync(Showtime hall);
    public Task<int> UpdateAsync(Showtime hall);
    public Task DeleteAsync(int id);
}

public class ShowtimeService : IShowtimeService
{
    private readonly IDbContext _context;

    public ShowtimeService(IDbContext context)
    {
        _context = context;
    }
    public async Task<Showtime> GetByIdAsync(int id)
    {
        var sql=@"Select * from Showtimes where Id = @Id";
        var con = _context.newConnection();
        return await con.QueryFirstOrDefaultAsync<Showtime>(sql, new { Id = id });
    }

    public async Task<int> AddAsync(Showtime showtime)
    {
        int MovieId = showtime.MovieId;
        int HallId = showtime.HallId;
        DateTime StartsAt = showtime.StartsAt;
        decimal BasePrice = showtime.BasePrice;
        
        var sql = @"Insert into Showtimes(MovieId,HallId,StartsAt,BasePrice) values(@MovieId,@HallId,@StartsAt,@BasePrice)";
        var con = _context.newConnection();
        return await con.ExecuteAsync(sql,showtime);
    }

    public async Task<int> UpdateAsync(Showtime showtime)
    {
        int showtimeId = showtime.Id;
        int movieId = showtime.MovieId;
        int hallId = showtime.HallId;
        DateTime startsAt = showtime.StartsAt;
        decimal BasePrice = showtime.BasePrice;
        var sql = @"Update Showtimes set MovieId=@movieId,HallId=@hallId,StartsAt=@startsAt,BasePrice=@BasePrice where Id = @Id";
        var con= _context.newConnection();
        return await con.ExecuteAsync(sql,showtime);
    }

    public async Task DeleteAsync(int id)
    {
        int Id=id;
        var sql = @"Delete from Showtimes where Id = @Id";
        var con = _context.newConnection();
        con.ExecuteAsync(sql,Id);
    }
}