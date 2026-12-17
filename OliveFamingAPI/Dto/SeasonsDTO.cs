namespace OliveFarmingAPI.Dto;

public class SeasonSummaryDTO
{
    public string SeasonName { get; set; } = string.Empty;
    public double TotalKilograms { get; set; }
    public double TotalOil { get; set; }
}