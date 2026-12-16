using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OliveFarmingAPI.Data;
using OliveFarmingAPI.Dto;
using OliveFarmingAPI.DTOs;
using OliveFarmingAPI.Models;
using OliveFarmingAPI.Utils;

namespace OliveFarmingAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OliveTicketController : ControllerBase
{
    private readonly FarmingDbContext _context;

    // Inject BD connection
    public OliveTicketController(FarmingDbContext context)
    {
        _context = context;
    }

    // findBySeason -> GET: /api/OliveTicket/season
    [HttpGet("season", Name = "OliveTicketFindBySeason")]
    public async Task<ActionResult<List<OliveTicket>>> OliveTicketFindBySeason([FromQuery] string seasonName)
    {
        var userId = User.GetCurrentUserId();

        var season = await _context.Seasons.FirstOrDefaultAsync(s => s.Name == seasonName);
        if (season == null)
        {
            return NotFound(new { errors = new[] { "No se ha encontrado ninguna temporada con ese nombre" } });
        }

        // Get oliveTickets by seasonId
        var oliveTickets = await _context.OliveTicket
            .Where(r => r.SeasonId == season.Id && r.UserId == userId)
            .OrderBy(t => t.Date)
            .ToListAsync();

        if (!oliveTickets.Any())
        {
            return NotFound(new { errors = new[] { "No se ha encontrado ningún ticket de aceituna en la temporada " + seasonName } });
        }

        return Ok(oliveTickets);
    }

    // newOliveTicket -> POST: /api/OliveTicket
    [HttpPost(Name = "NewOliveTicket")]
    public async Task<ActionResult<string>> NewOliveTicket([FromBody] OliveTicketCreateDTO newLogDto)
    {
        var userId = User.GetCurrentUserId();

        // Check if season exists
        var season = await _context.Seasons.FirstOrDefaultAsync(s => s.Name == newLogDto.SeasonName);
        if (season == null)
        {
            return BadRequest(new { errors = new[] { "No existe una temporada agrícola con ese nombre" } });
        }

        // Mapping Season object
        var newLog = new OliveTicket
        {
            TicketNumber = newLogDto.TicketNumber,
            Date = newLogDto.Date,
            SeasonId = season.Id,
            UserId = userId,
            Kilograms = newLogDto.Kilograms,
            Product = newLogDto.Product,
            State = newLogDto.State,
            Efficiency = newLogDto.Efficiency,
            TotalOil = newLogDto.TotalOil,
            AcidityPercentage = newLogDto.AcidityPercentage,
            Grease = newLogDto.Grease,
            OliveTrees = newLogDto.OliveTrees,
            Variety = string.IsNullOrWhiteSpace(newLogDto.Variety) ? "Picual" : newLogDto.Variety,
            Description = newLogDto.Description,
        };

        // Save rain log
        _context.OliveTicket.Add(newLog);
        await _context.SaveChangesAsync();

        return Ok("Se ha introducido un nuevo ticket de aceituna");
    }

    // editOliveTicket -> PUT: /api/OliveTicket
    [HttpPut(Name = "EditOliveTicket")]
    public async Task<ActionResult<string>> EditOliveTicket([FromBody] EditOliveTicketDTO editLogDto)
    {
        var userId = User.GetCurrentUserId();

        //Check if rain log exists
        var logToUpdate = await _context.OliveTicket.FirstOrDefaultAsync(r => r.Id == editLogDto.Id && r.UserId == userId);
        if (logToUpdate == null)
        {
            return NotFound(new { errors = new[] { "No se encontró el ticket de aceituna." } });
        }

        // Check if season exists
        var season = await _context.Seasons.FirstOrDefaultAsync(s => s.Name == editLogDto.SeasonName);
        if (season == null)
        {
            return BadRequest(new { errors = new[] { "No existe una temporada agrícola con ese nombre" } });
        }

        // Mapping Season object
        logToUpdate.TicketNumber = editLogDto.TicketNumber;
        logToUpdate.Date = editLogDto.Date;
        logToUpdate.Kilograms = editLogDto.Kilograms;
        logToUpdate.Product = editLogDto.Product;
        logToUpdate.State = editLogDto.State;
        logToUpdate.Efficiency = editLogDto.Efficiency;
        logToUpdate.TotalOil = editLogDto.TotalOil;
        logToUpdate.AcidityPercentage = editLogDto.AcidityPercentage;
        logToUpdate.Grease = editLogDto.Grease;
        logToUpdate.OliveTrees = editLogDto.OliveTrees;
        logToUpdate.Variety = string.IsNullOrWhiteSpace(editLogDto.Variety) ? "Picual" : editLogDto.Variety;
        logToUpdate.Description = editLogDto.Description;
        logToUpdate.SeasonId = season.Id;

        // Save changes
        await _context.SaveChangesAsync();

        return Ok("Se ha modificado un vale de aceituna");
    }

    // deleteOliveTicket -> DELETE: /api/OliveTicket/{id}
    [HttpDelete("{id}", Name = "DeleteOliveTicket")]
    public async Task<ActionResult<string>> DeleteOliveTicket(int id)
    {
        var userId = User.GetCurrentUserId();

        // Find oliveTicket by ID
        var oliveTicket = await _context.OliveTicket.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (oliveTicket == null)
        {
            return NotFound(new { errors = new[] { "No se ha encontrado un Vale de Aceituna con ese ID" } });
        }

        // Remove rain log
        _context.OliveTicket.Remove(oliveTicket);
        await _context.SaveChangesAsync();

        return Ok("Se ha eliminado el Vale de Aceituna");
    }

    // seasonKilograms -> GET: /api/OliveTicket/seasonLiters
    [HttpGet("seasonKilograms", Name = "SeasonKilograms")]
    public async Task<ActionResult<SeasonKilogramsDTO>> SeasonKilograms([FromQuery] string seasonName)
    {
        var userId = User.GetCurrentUserId();

        var seasonExists = await _context.Seasons.FirstOrDefaultAsync(s => s.Name == seasonName);
        if (seasonExists == null)
        {
            return NotFound(new { errors = new[] { "No se ha encontrado ninguna temporada con ese nombre" } });
        }

        // Get the total liters for a specific season
        var totalLiters = await _context.OliveTicket
            .Where(r => r.SeasonId == seasonExists.Id && r.UserId == userId)
            .SumAsync(r => r.Kilograms);

        return Ok(new SeasonKilogramsDTO { Kilograms = totalLiters });
    }

    // seasonsSummary -> GET: /api/OliveTicket/seasonsSummary
    [HttpGet("seasonsSummary", Name = "OliveTicketSeasonsSummary")]
    public async Task<ActionResult<List<SeasonSummaryDTO>>> SeasonsSummary()
    {
        var userId = User.GetCurrentUserId();

        var summary = await _context.OliveTicket
            .Where(t => t.UserId == userId)
            .Join(
                _context.Seasons,
                ticket => ticket.SeasonId,
                season => season.Id,
                (ticket, season) => new { ticket, season.Name }
            )
            .GroupBy(x => x.Name)
            .Select(g => new SeasonSummaryDTO
            {
                SeasonName = g.Key,
                TotalKilograms = g.Sum(x => x.ticket.Kilograms),
                TotalOil = Math.Round(g.Sum(x => x.ticket.TotalOil), 2)
            })
            .OrderBy(x => x.SeasonName)
            .ToListAsync();

        return Ok(summary);
    }
}