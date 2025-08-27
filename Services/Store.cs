using System.Text.Json;
using ParkingWasm.Models;

namespace ParkingWasm.Services;

public class Store
{
    private const string Key = "pmdb_wasm_v1";
    private readonly ILocalStorage _ls;
    private Db _db = new();

    private static readonly JsonSerializerOptions J = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = false };

    public Store(ILocalStorage ls) => _ls = ls;

    public async Task InitAsync()
    {
        var json = await _ls.GetAsync(Key);
        _db = json is null ? new Db() : (JsonSerializer.Deserialize<Db>(json, J) ?? new Db());
        await SaveAsync(); // camel-case ∫∏¡§
    }

    private Task SaveAsync()
        => _ls.SetAsync(Key, JsonSerializer.Serialize(_db, J)).AsTask();

    public Db Raw => _db;
    public IReadOnlyList<User> Users => _db.Users;
    public IReadOnlyList<ParkingUsage> Usages => _db.Usages;
    public IReadOnlyList<ParkingReturn> Returns => _db.Returns;
    public IReadOnlyList<ExternalParking> Externals => _db.Externals;
    public Settings Settings => _db.Settings;

    // Helpers
    public static string NewId(string p) => $"{p}_{Guid.NewGuid():N}".Substring(0, 20);

    // Users
    public async Task AddUser(string name, string dept, bool hasPass)
    {
        _db.Users.Add(new User(NewId("user"), name, dept, hasPass, DateTime.UtcNow));
        await SaveAsync();
    }
    public async Task UpdateUser(User u)
    {
        var i = _db.Users.FindIndex(x => x.Id == u.Id);
        if (i >= 0) _db.Users[i] = u;
        await SaveAsync();
    }
    public async Task DeleteUser(string id)
    {
        _db.Users.RemoveAll(x => x.Id == id);
        await SaveAsync();
    }

    // Records
    public async Task AddUsage(string userId, DateTime when, string location)
    { _db.Usages.Add(new ParkingUsage(NewId("usage"), userId, when, location, false)); await SaveAsync(); }

    public async Task AddReturn(string userId, DateTime when, string location, string? usageId)
    { _db.Returns.Add(new ParkingReturn(NewId("return"), userId, when, location, usageId)); await SaveAsync(); }

    public async Task AddExternal(string userId, DateTime when, string location, string parkingName, decimal cost, double hours)
    {
        _db.Externals.Add(new ExternalParking(NewId("ext"), userId, when, location, parkingName, cost, hours));
        await SaveAsync();
    }

    public string NameOf(string id) => _db.Users.FirstOrDefault(u => u.Id == id)?.Name ?? "(ªË¡¶µ )";
}
