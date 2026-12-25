using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OliveFarmingAPI.Data;
using OliveFarmingAPI.DTOs;
using OliveFarmingAPI.Models;
using OliveFarmingAPI.Utils;

namespace OliveFarmingAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")] // Base route /api/Rain
public class RainController : ControllerBase
{
    private readonly FarmingDbContext _context;

    // Inject BD connection
    public RainController(FarmingDbContext context)
    {
        _context = context;
    }

    // findBySeason -> GET: /api/Rain/season
    [HttpGet("season", Name = "RainFindBySeason")]
    public async Task<ActionResult<List<RainLog>>> RainFindBySeason([FromQuery] string seasonName)
    {
        var userId = User.GetCurrentUserId();

        var season = await _context.Seasons.FirstOrDefaultAsync(s => s.Name == seasonName);
        if (season == null)
        {
            return NotFound(new { errors = new[] { "No se ha encontrado ninguna temporada con ese nombre" } });
        }

        // Get rainLogs by seasonId
        var rainLogs = await _context.RainLogs
            .Where(r => r.SeasonId == season.Id && r.UserId == userId)
            .ToListAsync();

        if (!rainLogs.Any())
        {
            return NotFound(new { errors = new[] { "No se ha encontrado ningún registro de lluvias en la temporada " + seasonName } });
        }

        return Ok(rainLogs);
    }

    // newRainLog -> POST: /api/Rain
    [HttpPost(Name = "NewRainLog")]
    public async Task<ActionResult<string>> NewRainLog([FromBody] RainLogCreateDTO newLogDto)
    {
        var userId = User.GetCurrentUserId();

        // Check if season exists
        var season = await _context.Seasons.FirstOrDefaultAsync(s => s.Name == newLogDto.SeasonName);
        if (season == null)
        {
            return BadRequest(new { errors = new[] { "No existe una temporada agrícola con ese nombre" } });
        }

        // Mapping Season object
        var newLog = new RainLog
        {
            Date = newLogDto.Date,
            Liters = newLogDto.Liters,
            SeasonId = season.Id,
            UserId = userId
        };

        // Save rain log
        _context.RainLogs.Add(newLog);
        await _context.SaveChangesAsync();

        return Ok("Se ha introducido un nuevo registro de lluvia");
    }

    // editRainLog -> PUT: /api/Rain
    [HttpPut(Name = "EditRainLog")]
    public async Task<ActionResult<string>> EditRainLog([FromBody] EditRainLogDTO editLogDto)
    {
        var userId = User.GetCurrentUserId();

        //Check if rain log exists
        var logToUpdate = await _context.RainLogs.FirstOrDefaultAsync(r => r.Id == editLogDto.Id && r.UserId == userId);
        if (logToUpdate == null)
        {
            return NotFound(new { errors = new[] { "No se encontró el registro de lluvia." } });
        }

        // Check if season exists
        var season = await _context.Seasons.FirstOrDefaultAsync(s => s.Name == editLogDto.SeasonName);
        if (season == null)
        {
            return BadRequest(new { errors = new[] { "No existe una temporada agrícola con ese nombre" } });
        }

        // Mapping Season object
        logToUpdate.Date = editLogDto.Date;
        logToUpdate.Liters = editLogDto.Liters;
        logToUpdate.SeasonId = season.Id;

        // Save changes
        await _context.SaveChangesAsync();

        return Ok("Se ha modificado un registro de lluvia");
    }

    // deleteRainLog -> DELETE: /api/Rain/{id}
    [HttpDelete("{id}", Name = "DeleteRainLog")]
    public async Task<ActionResult<string>> DeleteRainLog(int id)
    {
        var userId = User.GetCurrentUserId();

        // Find rainLog by ID
        var rainLog = await _context.RainLogs.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (rainLog == null)
        {
            return NotFound(new { errors = new[] { "No se ha encontrado un registro de lluvia con ese ID" } });
        }

        // Remove rain log
        _context.RainLogs.Remove(rainLog);
        await _context.SaveChangesAsync();

        return Ok("Se ha eliminado el registro de lluvia");
    }

    // seasonLiters -> GET: /api/Rain/seasonLiters
    [HttpGet("seasonLiters", Name = "SeasonLiters")]
    public async Task<ActionResult<SeasonLitersDTO>> SeasonLiters([FromQuery] string seasonName)
    {
        var userId = User.GetCurrentUserId();

        var seasonExists = await _context.Seasons.FirstOrDefaultAsync(s => s.Name == seasonName);
        if (seasonExists == null)
        {
            return NotFound(new { errors = new[] { "No se ha encontrado ninguna temporada con ese nombre" } });
        }

        // Get the total liters for a specific season
        var totalLiters = await _context.RainLogs
            .Where(r => r.SeasonId == seasonExists.Id && r.UserId == userId)
            .SumAsync(r => r.Liters);

        return Ok(new SeasonLitersDTO { Liters = totalLiters });
    }

    // GET: /api/Rain/seasonsSummary
    [HttpGet("seasonsSummary", Name = "RainSeasonsSummary")]
    public async Task<ActionResult<List<RainSeasonSummaryDTO>>> SeasonsSummary()
    {
        var userId = User.GetCurrentUserId();

        var summary = await _context.RainLogs
            .Where(r => r.UserId == userId)
            .Join(
                _context.Seasons,
                rain => rain.SeasonId,
                season => season.Id,
                (rain, season) => new { rain, season.Name }
            )
            .GroupBy(x => x.Name)
            .Select(g => new RainSeasonSummaryDTO
            {
                SeasonName = g.Key,
                TotalLiters = Math.Round(g.Sum(x => x.rain.Liters), 2)
            })
            .OrderBy(x => x.SeasonName)
            .ToListAsync();

        return Ok(summary);
    }
}