using hubd.Data; // »ÁÏÂÌËÚÂ using Ì‡ hubd.Data (Ò ·ÓÎ¸¯ÓÈ ·ÛÍ‚˚)
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Configure PostgreSQL connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
}

// »«Ã≈Õ»“≈: HubDbContext Ì‡ ApplicationDbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Check database connection and apply migrations
using (var scope = app.Services.CreateScope())
{
    // »«Ã≈Õ»“≈: HubDbContext Ì‡ ApplicationDbContext
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        // Apply any pending migrations
        await dbContext.Database.MigrateAsync();
        Console.WriteLine("Migrations applied successfully.");

        var canConnect = await dbContext.Database.CanConnectAsync();
        Console.WriteLine($"Database connection: {canConnect}");

        if (canConnect)
        {
            try
            {
                var studentsCount = await dbContext.Students.CountAsync();
                Console.WriteLine($"Students in database: {studentsCount}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Table might not exist yet: {ex.Message}");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database initialization error: {ex.Message}");
    }
}

Console.WriteLine($"Application started on: {app.Urls}");
app.Run();