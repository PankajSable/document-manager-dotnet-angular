using DocManager.Api.Entities;

namespace DocManager.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db, IConfiguration config)
    {
        db.Database.EnsureCreated();
        if (db.Users.Any()) return;
        var adminPassword = config["Seed:AdminPassword"] ?? "Admin@123";
        db.Users.Add(new AppUser { Username = "admin", Role = "Admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword) });
        if (config["Seed:DemoPassword"] is { Length: > 0 } demo)
            db.Users.Add(new AppUser { Username = "demo", Role = "Staff", PasswordHash = BCrypt.Net.BCrypt.HashPassword(demo) });
        db.SaveChanges();
    }
}
