namespace ParkingWasm.Models;

public record User(string Id, string Name, string Dept, bool HasPass, DateTime CreatedAt);

public record ParkingUsage(string Id, string UserId, DateTime When, string Location, bool Returned);
public record ParkingReturn(string Id, string UserId, DateTime When, string Location, string? UsageId);
public record ExternalParking(string Id, string UserId, DateTime When, string Location, string ParkingName, decimal Cost, double Hours);

public class Settings
{
    public decimal MonthlyCostLimit { get; set; } = 300_000M;
    public string Theme { get; set; } = "light";
}

public class Db
{
    public List<User> Users { get; set; } = new();
    public List<ParkingUsage> Usages { get; set; } = new();
    public List<ParkingReturn> Returns { get; set; } = new();
    public List<ExternalParking> Externals { get; set; } = new();
    public Settings Settings { get; set; } = new();
}
