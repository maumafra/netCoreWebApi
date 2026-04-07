// Código principal com endpoints configurados
using ContactService.ApplicationDbContext;
using Microsoft.EntityFrameworkCore;

namespace ContactService 
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<AppDbContext>(options => 
                //options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
                options.UseSqlite($"Data Source={builder.Environment.ContentRootPath}/contacts.db")
            );
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            // Para habilitar o modo Development, tem 2 métodos:
            // 1: Ajustar o launchSettings.json da IDE.
            // 2: Executando o seguinte comando no PowerShell: $Env:ASPNETCORE_ENVIRONMENT = "Development". (Recomendado)
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseRouting();
            app.MapControllers();
            app.Run();
        }
    }
}