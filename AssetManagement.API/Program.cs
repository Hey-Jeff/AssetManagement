using AssetManagement.Core.Datos;
using AssetManagement.Core.Entidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Principal")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:Principal.");
builder.Services.AddDbContext<AssetManagementDbContext>(o => o.UseSqlServer(connection));
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
if (args.Contains("--seed-admin")) {
    using var scope = app.Services.CreateScope();
    await DbInitializer.CrearAdministradorAsync(scope.ServiceProvider, app.Configuration);
    return;
}
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.Run();
