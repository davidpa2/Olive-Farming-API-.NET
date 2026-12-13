namespace OliveFarmingAPI.DTOs;

public class OliveTicketCreateDTO
{
    public int TicketNumber { get; set; }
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
    public required string SeasonName { get; set; }
}

public class EditOliveTicketDTO
{
    public int Id { get; set; }
    public int TicketNumber { get; set; }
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
    public required string SeasonName { get; set; }
}

public class SeasonKilogramsDTO
{
    public double Kilograms { get; set; }
}