using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OliveFarmingAPI.Data;
using OliveFarmingAPI.DTOs;
using OliveFarmingAPI.Models;
using OliveFarmingAPI.Utils;

namespace OliveFarmingAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BalanceController : ControllerBase
    {
        private readonly FarmingDbContext _context;

        public BalanceController(FarmingDbContext context)
        {
            _context = context;
        }

        // GET: /api/Balance/findBySeason?seasonName=25/26
        [HttpGet("findBySeason", Name = "FindBalanceBySeason")]
        public async Task<ActionResult<List<FinancialRecord>>> FindBySeason([FromQuery] string seasonName)
        {
            var userId = User.GetCurrentUserId();
            var season = await _context.Seasons.FirstOrDefaultAsync(s => s.Name == seasonName);
            if (season == null) return NotFound("Temporada no encontrada");

            var records = await _context.FinancialRecords
                .Where(r => r.UserId == userId && r.SeasonId == season.Id)
                .OrderByDescending(r => r.Date)
                .ThenByDescending(r => r.Id)
                .ToListAsync();

            return Ok(records);
        }

        // POST: /api/Balance
        [HttpPost(Name = "CreateFinancialRecord")]
        public async Task<ActionResult<FinancialRecord>> Create([FromBody] CreateFinancialRecordDto dto)
        {
            var userId = User.GetCurrentUserId();
            var season = await _context.Seasons.FirstOrDefaultAsync(s => s.Name == dto.SeasonName);
            if (season == null) return BadRequest("Temporada no válida");

            var record = new FinancialRecord
            {
                UserId = userId,
                SeasonId = season.Id,
                Date = dto.Date,
                Type = dto.Type,
                Category = dto.Category,
                Description = dto.Description,
                Amount = Math.Abs(dto.Amount) // Always positive, type property decides the symbol
            };

            _context.FinancialRecords.Add(record);
            await _context.SaveChangesAsync();

            return Ok(record);
        }

        // PUT: /api/Balance
        [HttpPut(Name = "EditFinancialRecord")]
        public async Task<ActionResult<FinancialRecord>> Edit([FromBody] EditFinancialRecordDto dto)
        {
            var userId = User.GetCurrentUserId();
            var record = await _context.FinancialRecords
                .FirstOrDefaultAsync(r => r.Id == dto.Id && r.UserId == userId);

            if (record == null) return NotFound("Registro no encontrado");

            record.Date = dto.Date;
            record.Type = dto.Type;
            record.Category = dto.Category;
            record.Description = dto.Description;
            record.Amount = Math.Abs(dto.Amount);

            await _context.SaveChangesAsync();

            return Ok(record);
        }

        // DELETE: /api/Balance/{id}
        [HttpDelete("{id}", Name = "DeleteFinancialRecord")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.GetCurrentUserId();
            var record = await _context.FinancialRecords
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (record == null) return NotFound("Registro no encontrado");

            _context.FinancialRecords.Remove(record);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: /api/Balance/seasonsSummary
        [HttpGet("seasonsSummary", Name = "BalanceSeasonsSummary")]
        public async Task<ActionResult<List<BalanceSeasonSummaryDto>>> SeasonsSummary()
        {
            var userId = User.GetCurrentUserId();

            var summary = await _context.FinancialRecords
                .Where(r => r.UserId == userId)
                .Join(
                    _context.Seasons,
                    rec => rec.SeasonId,
                    season => season.Id,
                    (rec, season) => new { rec, season.Name }
                )
                .GroupBy(x => x.Name)
                .Select(g => new BalanceSeasonSummaryDto
                {
                    SeasonName = g.Key,
                    TotalIncome = g.Where(x => x.rec.Type == "Income").Sum(x => x.rec.Amount),
                    TotalExpense = g.Where(x => x.rec.Type == "Expense").Sum(x => x.rec.Amount),
                    NetBalance = g.Where(x => x.rec.Type == "Income").Sum(x => x.rec.Amount)
                                - g.Where(x => x.rec.Type == "Expense").Sum(x => x.rec.Amount)
                })
                .OrderBy(x => x.SeasonName)
                .ToListAsync();

            return Ok(summary);
        }
    }
}