using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HealthServicesApi.Data;
using HealthServicesApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure services.  The connection string can be overridden in
// appsettings.json.  By default the application uses a LocalDB
// instance.  Adjust the connection string to point at your SQL
// Server installation before running migrations.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection") ??
        "Server=(localdb)\\mssqllocaldb;Database=HealthServicesDb;Trusted_Connection=True;MultipleActiveResultSets=true"));

// Register Identity for user and role management.  Identity will
// persist users into the same database as your application data.
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Add controllers and Swagger for API exploration.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// You could configure JWT authentication here if desired.

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();