using EfMigrationsDemo;
using EfMigrationsDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // (opsiyonel ama ekleyelim)
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Connection string'i güvenli şekilde oku:
// 1) appsettings(.{Environment}).json -> ConnectionStrings:DefaultConnection
// 2) ENV var: DefaultConnection
// 3) Son çare: local fallback
var connString = builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]
               ?? Environment.GetEnvironmentVariable("DefaultConnection")
               ?? "Server=.;Database=EfMigDemo;Trusted_Connection=True;TrustServerCertificate=True";

// SQL Server provider
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connString, sql =>
    {
        sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
    }));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build(); // ← DÜZELTİLEN KISIM

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "✅ EF Migrations Demo API is running...");

app.Run();
