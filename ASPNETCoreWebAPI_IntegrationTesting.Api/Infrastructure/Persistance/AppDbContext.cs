using ASPNETCoreWebAPI_IntegrationTesting.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ASPNETCoreWebAPI_IntegrationTesting.Api.Infrastructure.Persistance;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
      : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();
}
