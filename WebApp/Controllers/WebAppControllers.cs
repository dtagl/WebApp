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
        
        return _showtimeService.GetById(showtimeId);
    }

    [HttpPost("/Create-Movie")]
    public IActionResult CreateMovie([FromBody] Movie movie)
    {
        _movieService.Add(movie);
        return Ok(movie);
    }
    [HttpPost("/Create-Hall")]
    public IActionResult CreateHall([FromBody] Hall hall)
    {
        _hallService.Add(hall);
        return Ok(hall);
    }
    [HttpPost("/Create-Showtime")]
    public IActionResult CreateShowtime([FromBody] Showtime showtime)
    {
        _showtimeService.Add(showtime);
        return Ok(showtime);
    }

    [HttpDelete("/Remove-movie-by-id")]
    public IActionResult RemoveMovieById([FromQuery] int id)
    {
        _movieService.Delete(id);
        return Ok(id);
    }
    [HttpDelete("/Remove-hall-by-id")]
    public IActionResult RemoveHallById([FromQuery] int id)
    {
        _hallService.Delete(id);
        return Ok(id);
    }
    [HttpDelete("/Remove-showtime-by-id")]
    public IActionResult RemoveShowtimeById([FromQuery] int id)
    {
        _showtimeService.Delete(id);
        return Ok(id);
    }
    [HttpPut("/Update-Movie-by-id")]
    public IActionResult UpdateMovieById([FromBody] Movie movie)
    {
        _movieService.Update(movie);
        return Ok(movie);
    }
    [HttpPut("/Update-Hall-by-id")]
    public IActionResult UpdateHallById([FromBody] Hall hall)
    {
        _hallService.Update(hall);
        return Ok(hall);
    }
    [HttpPut("/Update-Showtime-by-id")]
    public IActionResult UpdateShowtimeById([FromBody] Showtime showtime)
    {
        _showtimeService.Update(showtime);
        return Ok(showtime);
    }

    [HttpPost("/Sell-Ticket")]
    public IActionResult SellTicket([FromBody] Ticket ticket)
    {
        _ticketService.SellTicket(ticket);
        return Ok(ticket);
    }

    [HttpGet("/Get-Movies-By-Genre")]
    public List<Movie> GetMoviesByGenreAction()
    {
        return _ticketService.GetMoviesByGenre();
    }

    [HttpGet("/Get-Movies-By-Date")]
    public List<Movie> GetMoviesByDateAction()
    {
        return _ticketService.GetMoviesByDate();
    }

    [HttpGet("/Get-Movies-By-Popularity")]
    public List<Movie> GetMoviesByPopularityAction()
    {
        return _ticketService.GetMoviesByPopularity();
    }
    [HttpGet("/Get-Hall-stats")]
    public List<int> HallStatisticAction([FromQuery ]int id)
    {
        return _ticketService.HallStatistics();
    }
}