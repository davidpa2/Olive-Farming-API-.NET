namespace OliveFarmingAPI.DTOs;

public class RainLogCreateDTO
{
    public DateTime Date { get; set; }
    public double Liters { get; set; }
    public required string SeasonName { get; set; }
}