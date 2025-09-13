using Dapper;
using WebApp.Data;
using WebApp.Data.Entity;
namespace WebApp.Services;

public interface ITicketService
{
    public Task SellTicketAsync(Ticket ticket);
    public Task<List<Movie>> GetMoviesByGenreAsync();
    public Task<List<Movie>> GetMoviesByDateAsync();
    public Task<List<Movie>> GetMoviesByPopularityAsync();
    public Task<List<int>> HallStatisticsAsync();
}
public class TicketService:ITicketService
{
    private readonly IDbContext _context;
    public TicketService(IDbContext context)
    {
        _context = context;
    }
    public async Task SellTicketAsync(Ticket ticket)
    {
        var sql="Insert into Tickets values(@HallId,@MovieId,@Date)";
        using var con= _context.newConnection().ExecuteAsync(sql, ticket);
    }

    public async Task<List<Movie>> GetMoviesByGenreAsync()
    {
        var sql = "Select * from Movies Order by Genre";
        using var con = _context.newConnection();
        var result = await con.QueryAsync<Movie>(sql);
        return result.ToList();
    }

    public async Task<List<Movie>> GetMoviesByDateAsync()
    {
        var sql = "Select * from Movies Order by Date";
        using var con = _context.newConnection();
        var result = await con.QueryAsync<Movie>(sql);
        return result.ToList();
    }

    public async Task<List<Movie>> GetMoviesByPopularityAsync()
    {
        var sql = "Select t.Count(*) as c, s.MovieId from Tickets as t join Showtimes as s on t.ShowTimeId=s.Id GROUP BY MovieId ORDER BY c";
        using var con = _context.newConnection();
        var result = await con.QueryAsync<Movie>(sql);
        return result.ToList();
    }

    public async Task<List<int>> HallStatisticsAsync()
    {
        var sql = "Select Count(*) as c, s.HallId, h.Capacity-Count(*) as svobodno from Showtimes as s join Halls as h on s.HallId=h.Id GROUP BY s.HallId, h.capacity";
        using var con = _context.newConnection();
        var result=await con.QueryAsync<int>(sql);
        return result.ToList();
    }
}