namespace StudentAPI.Models.DTOs.Debug;

public class DebugSeedStatusResponse
{
    public string Environment { get; set; } = string.Empty;
    public bool Seeded { get; set; }
    public DebugSeedCountsResponse Counts { get; set; } = new();
}
