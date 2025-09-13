using WebApp.Data.Entity;
using Dapper;
using WebApp.Data;
namespace WebApp.Services;

public interface IShowtimeService
{
    public Showtime GetById(int id);
    public int Add(Showtime hall);
    public int Update(Showtime hall);
    public void Delete(int id);
}

public class ShowtimeService : IShowtimeService
{
    private readonly IDbContext _context;

    public ShowtimeService(IDbContext context)
    {
        _context = context;
    }
    public Showtime GetById(int id)
    {
        var sql=@"Select * from Showtimes where Id = @Id";
        return _context.newConnection().QueryFirstOrDefault<Showtime>(sql, new { Id = id });
    }

    public int Add(Showtime showtime)
    {
        int MovieId = showtime.MovieId;
        int HallId = showtime.HallId;
        DateTime StartsAt = showtime.StartsAt;
        decimal BasePrice = showtime.BasePrice;
        
        var sql = @"Insert into Showtimes(MovieId,HallId,StartsAt,BasePrice) values(@MovieId,@HallId,@StartsAt,@BasePrice)";
        return _context.newConnection().Execute(sql,showtime);
    }

    public int Update(Showtime showtime)
    {
        int showtimeId = showtime.Id;
        int movieId = showtime.MovieId;
        int hallId = showtime.HallId;
        DateTime startsAt = showtime.StartsAt;
        decimal BasePrice = showtime.BasePrice;
        var sql = @"Update Showtimes set MovieId=@movieId,HallId=@hallId,StartsAt=@startsAt,BasePrice=@BasePrice where Id = @Id";
        return _context.newConnection().Execute(sql,showtime);
    }

    public void Delete(int id)
    {
        int Id=id;
        var sql = @"Delete from Showtimes where Id = @Id";
        _context.newConnection().Execute(sql,Id);
    }
}