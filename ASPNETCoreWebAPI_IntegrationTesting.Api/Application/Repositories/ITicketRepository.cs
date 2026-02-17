using ASPNETCoreWebAPI_IntegrationTesting.Api.Domain.Entities;

namespace ASPNETCoreWebAPI_IntegrationTesting.Api.Application.Repositories;

public interface ITicketRepository
{
    Task<Ticket> AddAsync(Ticket ticket);
}

