using Ecommerce.Module.User.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------
// PostgreSQL Connection
// ---------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// ---------------------------
// Register DbContexts
// ---------------------------
builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsql => npgsql.MigrationsAssembly("Ecommerce.Module.User")
    )
);

// ---------------------------
// Controllers from modules
// ---------------------------
builder.Services.AddControllers()
    .AddApplicationPart(typeof(UserDbContext).Assembly);

// ---------------------------
var app = builder.Build();

// Auto-migrate in dev
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();
    db.Database.Migrate();
}

app.MapControllers();
app.Run();
