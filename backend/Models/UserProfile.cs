namespace NippardCoach.Api.Models;

public class UserProfile
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double WeightKg { get; set; }
    public double HeightCm { get; set; }
    public string Goal { get; set; } = string.Empty;
}
