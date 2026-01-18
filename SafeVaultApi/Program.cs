using SafeVaultApi.Services;
using SafeVaultApi.Data;
using SafeVaultApi.Models; 
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddScoped<InputValidator>();
builder.Services.AddScoped<DatabaseHandler>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddDbContext<SafeVaultContext>(options =>
    options.UseInMemoryDatabase("SafeVaultDb"));


    // Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 🌱 Seed initial users into the InMemory DB
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SafeVaultContext>();

    if (!context.Users.Any())
    {
        context.Users.Add(new User
        {
            Username = "admin",
            Email = "admin@safevault.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("AdminPass123"),
            Role = "admin"
        });

        context.Users.Add(new User
        {
            Username = "user",
            Email = "user@safevault.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("UserPass123"),
            Role = "user"
        });

        context.SaveChanges();
    }
}

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/", () => "SafeVault API running with InMemory DB!");

// app.MapPost("/api/users", (UserDto user, InputValidator validator, DatabaseHandler db) =>
// {
//     var cleanUsername = validator.Sanitize(user.Username);
//     var cleanEmail = validator.Sanitize(user.Email);

//     if (!validator.IsValidEmail(cleanEmail))
//         return Results.BadRequest("Invalid email format.");

//     // Hash the password before storing
//     var passwordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);

//     db.InsertUser(cleanUsername, cleanEmail, passwordHash, "user");
//     return Results.Ok("User securely added.");
// });

// filepath: SafeVaultApi/Program.cs
// ...existing code...
app.MapPost("/api/users", async (UserDto user, InputValidator validator, SafeVaultContext context) =>
{
    var cleanUsername = validator.Sanitize(user.Username);
    var cleanEmail = validator.Sanitize(user.Email);

    if (!validator.IsValidEmail(cleanEmail))
        return Results.BadRequest("Invalid email format.");

    var passwordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);

    context.Users.Add(new User
    {
        Username = cleanUsername,
        Email = cleanEmail,
        PasswordHash = passwordHash,
        Role = "user"
    });

    await context.SaveChangesAsync();
    return Results.Ok("User securely added.");
});

app.MapGet("/api/usersmore", (SafeVaultContext context) =>
{
    var users = context.Users.Select(u => new { u.UserId, u.Username, u.Email, u.Role }).ToList();
    return Results.Ok(users);
});
// ...existing code...

app.MapGet("/api/usersless", (DatabaseHandler db) =>
{
    var users = db.GetAllUsers();
    return Results.Ok(users);
});

// Enable CORS
app.UseCors("AllowAll");
app.Run();

record UserDto(string Username, string Email, string Password);

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
