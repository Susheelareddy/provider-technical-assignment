using Microsoft.EntityFrameworkCore;
using SusheelaAssessment.Application.Services;
using SusheelaAssessment.Domain.Interfaces;
using SusheelaAssessment.Infrastructure;
using SusheelaAssessment.Infrastructure.Persistence;
using SusheelaAssessment.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IProviderRepository, ProviderRepository>();
builder.Services.AddScoped<ILicenseRepository, LicenseRepository>();

// Services
builder.Services.AddScoped<IProviderService, ProviderService>();
builder.Services.AddScoped<ILicenseService, LicenseService>();

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Initialize database with migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // Apply migrations
    db.Database.Migrate();
    
    // Seed data
    await DbInitializer.InitializeAsync(db);
}

app.Run();
