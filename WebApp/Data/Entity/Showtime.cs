using System.ComponentModel.DataAnnotations;

namespace WebApp.Data.Entity;

public class Showtime
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int HallId { get; set; }
    public DateTime StartsAt { get; set; }
    public decimal BasePrice{ get; set; }
}