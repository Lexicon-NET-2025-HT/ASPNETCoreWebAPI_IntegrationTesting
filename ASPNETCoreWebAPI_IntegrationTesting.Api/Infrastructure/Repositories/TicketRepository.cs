using ASPNETCoreWebAPI_IntegrationTesting.Api.Application.Repositories;
using ASPNETCoreWebAPI_IntegrationTesting.Api.Domain.Entities;
using ASPNETCoreWebAPI_IntegrationTesting.Api.Infrastructure.Persistance;

namespace ASPNETCoreWebAPI_IntegrationTesting.Api.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _dbContext;

    public TicketRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Ticket> AddAsync(Ticket ticket)
    {
        _dbContext.Tickets.Add(ticket);

        await _dbContext.SaveChangesAsync();

        return ticket;
    }
}
