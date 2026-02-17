using ASPNETCoreWebAPI_IntegrationTesting.Api.Application.Repositories;
using ASPNETCoreWebAPI_IntegrationTesting.Api.Application.Services;
using ASPNETCoreWebAPI_IntegrationTesting.Api.Domain.Entities;

namespace ASPNETCoreWebAPI_IntegrationTesting.Api.Infrastructure.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<Ticket> CreateTicketAsync(CreateTicketRequest request)
    {
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };

        return await _ticketRepository.AddAsync(ticket);
    }
}
