using Microsoft.EntityFrameworkCore;
using AcademiEnroll.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using System;
using AcademiEnroll.Models;

var builder = WebApplication.CreateBuilder(args);

// Configurar servicios
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AcademiEnrollContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("AcademiEnrollConnection"));
});

// Registrar MantenimientoEstudiante
builder.Services.AddScoped<MantenimientoEstudiante>();

// Registrar MantenimientoUsuario
builder.Services.AddScoped<MantenimientoUsuario>();

// Registrar MantenimientoMensaje
builder.Services.AddScoped<MantenimientoMensaje>();

// Configurar autenticación por cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.LogoutPath = "/Home/CerrarSesion";
        options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(15);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configurar middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}");

// Execute schema updates
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AcademiEnrollContext>();
        // Add CupoMaximo to Materias if not exists
        context.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'CupoMaximo' AND Object_ID = Object_ID(N'Materias'))
            BEGIN
                ALTER TABLE Materias ADD CupoMaximo int NOT NULL DEFAULT 30;
            END");

        // Add InscripcionesAbiertas to PeriodoGlobal if not exists
        context.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'InscripcionesAbiertas' AND Object_ID = Object_ID(N'PeriodoGlobal'))
            BEGIN
                ALTER TABLE PeriodoGlobal ADD InscripcionesAbiertas bit NOT NULL DEFAULT 1;
            END");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while updating the database schema.");
    }
}

app.Run();
