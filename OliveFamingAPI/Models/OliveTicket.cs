namespace OliveFarmingAPI.Models;

public class OliveTicket
{
    public int Id { get; set; }

    public int TicketNumber { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public DateTime Date { get; set; }
    public double Kilograms { get; set; }
    public string Product { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public double Efficiency { get; set; }
    public double TotalOil { get; set; }
    public double AcidityPercentage { get; set; }
    public double Grease { get; set; }
    public int OliveTrees { get; set; }
    public string Variety { get; set; } = "Picual";
    public string? Description { get; set; }

    // Foreign key
    public int SeasonId { get; set; }
}