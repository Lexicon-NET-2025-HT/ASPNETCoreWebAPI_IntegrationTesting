using ASPNETCoreWebAPI_IntegrationTesting.Api.Infrastructure.Persistance;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace ASPNETCoreWebAPI_IntegrationTesting.Tests.Infrastructure;

// Ger oss möjlighet modifiera konfiguration innan den körs
public class ApiFactory : WebApplicationFactory<Program>
{
    private SqliteConnection? _connection;

    // Låter oss ändra hur applikation startas
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // 1) Ta bort DbContext + options
            services.RemoveAll<AppDbContext>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();

            // 2) Ta bort options-setup som AddDbContext lägger till (kan innehålla UseSqlServer)
            services.RemoveAll<IConfigureOptions<DbContextOptions<AppDbContext>>>();
            services.RemoveAll<IOptionsChangeTokenSource<DbContextOptions<AppDbContext>>>();

            // Den typen är intern/namn-beroende, så vi tar bort via name-match:
            var toRemove = services
                .Where(d => d.ServiceType.FullName != null &&
                            d.ServiceType.FullName.Contains("IDbContextOptionsConfiguration") &&
                            d.ServiceType.GenericTypeArguments.Contains(typeof(AppDbContext)))
                .ToList();

            foreach (var d in toRemove)
                services.Remove(d);

            //// 4) Lägg till EN provider (InMemory)
            //services.AddDbContext<AppDbContext>(options =>
            //{
            //    options.UseInMemoryDatabase("ASPNETCoreWebAPI_IntegrationTesting");
            //});

            //// 2) Lägg till SQLite (en enda provider)
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlite(_connection);
            });

            // 5) Skapa DB
            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            db.Database.EnsureCreated();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection?.Dispose();
    }
}

