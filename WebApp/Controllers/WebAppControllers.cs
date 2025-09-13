using Microsoft.AspNetCore.Mvc;
using WebApp.Services;
using WebApp.Data.Entity;
namespace WebApp.Controllers;

public class WebAppControllers:ControllerBase
{
   
    private readonly IHallService _hallService;
    private readonly IMovieService _movieService;
    private readonly IShowtimeService _showtimeService;
    private readonly ITicketService _ticketService;

    public WebAppControllers( IHallService hallService, IMovieService movieService,IShowtimeService showtimeService, ITicketService ticketService)
    {
        _hallService = hallService;
        _movieService = movieService;
        _showtimeService = showtimeService;
        _ticketService = ticketService;
    }
    
    
    [HttpGet("/Get-by-HallId")]
    public async Task<Hall> GetHallAsync([FromQuery] int hallId)
    {
        return await _hallService.GetByIdAsync(hallId);
    }
    [HttpGet("/Get-by-MovieId")]
    public async Task<Movie> GetMovieAsync([FromQuery] int movieId)
    {
        return await _movieService.GetByIdAsync(movieId);
    }
    [HttpGet("/Get-by-ShowtimeId")]
    public async Task<Showtime> GetShowtimeAsync([FromQuery] int showtimeId)
    {
        
        return await _showtimeService.GetByIdAsync(showtimeId);
    }

    [HttpPost("/Create-Movie")]
    public async Task<int> CreateMovie([FromBody] Movie movie)
    {
        return await _movieService.AddAsync(movie);
    }
    [HttpPost("/Create-Hall")]
    public async Task<int> CreateHall([FromBody] Hall hall)
    {
        return await _hallService.AddAsync(hall);
    }
    [HttpPost("/Create-Showtime")]
    public async Task<int> CreateShowtime([FromBody] Showtime showtime)
    {
        
        return await _showtimeService.AddAsync(showtime);
    }

    [HttpDelete("/Remove-movie-by-id")]
    public IActionResult RemoveMovieById([FromQuery] int id)
    {
        _movieService.DeleteAsync(id);
        return Ok(id);
    }
    [HttpDelete("/Remove-hall-by-id")]
    public IActionResult RemoveHallById([FromQuery] int id)
    {
        _hallService.DeleteAsync(id);
        return Ok(id);
    }
    [HttpDelete("/Remove-showtime-by-id")]
    public IActionResult RemoveShowtimeById([FromQuery] int id)
    {
        _showtimeService.DeleteAsync(id);
        return Ok(id);
    }
    [HttpPut("/Update-Movie-by-id")]
    public async Task<int> UpdateMovieById([FromBody] Movie movie)
    {
        return await  _movieService.AddAsync(movie);    
    }
    [HttpPut("/Update-Hall-by-id")]
    public async Task<int> UpdateHallById([FromBody] Hall hall)
    {
        return await _hallService.UpdateAsync(hall);

    }
    [HttpPut("/Update-Showtime-by-id")]
    public async Task<int> UpdateShowtimeById([FromBody] Showtime showtime)
    {
        return await _showtimeService.UpdateAsync(showtime);

    }

    [HttpPost("/Sell-Ticket")]
    public IActionResult SellTicket([FromBody] Ticket ticket)
    {
        _ticketService.SellTicketAsync(ticket);
        return Ok(ticket);
    }

    [HttpGet("/Get-Movies-By-Genre")]
    public async Task<List<Movie>> GetMoviesByGenreAction()
    {
        return await _ticketService.GetMoviesByGenreAsync();
    }

    [HttpGet("/Get-Movies-By-Date")]
    public async Task<List<Movie>> GetMoviesByDateAction()
    {
        return await _ticketService.GetMoviesByDateAsync();
    }

    [HttpGet("/Get-Movies-By-Popularity")]
    public async Task<List<Movie>> GetMoviesByPopularityAction()
    {
        return await _ticketService.GetMoviesByPopularityAsync();
    }
    [HttpGet("/Get-Hall-stats")]
    public async Task<List<int>> HallStatisticAction([FromQuery ]int id)
    {
        return await _ticketService.HallStatisticsAsync();
    }
}