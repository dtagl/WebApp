namespace WebApp.Data.Entity;

public class Ticket
{
    public int Id { get; set; }
    public int ShowTimeId { get; set; }
    public int SeatNumber { get; set; }
    public DateTime SoldAt { get; set; }
    public decimal FinalPrice { get; set; }
}