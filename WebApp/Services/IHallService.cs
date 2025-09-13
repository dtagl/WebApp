using System.Data;
using WebApp.Data;
using WebApp.Data.Entity;

using Microsoft.AspNetCore.Identity;
using Npgsql;

using Dapper;

namespace WebApp.Services;

public interface IHallService
{
    public Task<Hall> GetByIdAsync(int id);
    public Task<int> AddAsync(Hall hall);
    public Task<int> UpdateAsync(Hall hall);
    public Task DeleteAsync(int id);
}
public class HallService : IHallService
{
    private readonly IDbContext _context;

    public HallService(IDbContext context)
    {
        _context = context;
    }
    
    public async Task<Hall> GetByIdAsync(int hallid)
    {
        var sql=@"Select * from Halls where Id = @id";
        using var con = _context.newConnection();
        return await con.QueryFirstOrDefaultAsync<Hall>(sql, new { id = hallid });
    }

    public async Task<int> AddAsync(Hall hall)
    {
        int Capacity=hall.Capacity;
        string Name=hall.Name;
        var sql = @"Insert into Halls(name,capacity) values(@Name,@Capacity)";
        using var con = _context.newConnection();
        return await con.ExecuteAsync(sql,hall);
    }

    public async Task<int> UpdateAsync(Hall hall)
    {
        int Id=hall.Id;
        int Capacity=hall.Capacity;
        string Name=hall.Name;
        var sql = @"Update Halls set Name = @Name, Capacity = @Capacity where Id = @Id";
        using var con = _context.newConnection();
        return await con.ExecuteAsync(sql,hall);
    }

    public async Task DeleteAsync(int id)
    {
        var sql = @"Delete from Halls where Id = @Id";
        _context.newConnection().ExecuteAsync(sql,new { Id = id });
    }
}