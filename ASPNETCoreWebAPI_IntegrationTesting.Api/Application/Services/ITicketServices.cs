using ASPNETCoreWebAPI_IntegrationTesting.Api.Domain.Entities;

namespace ASPNETCoreWebAPI_IntegrationTesting.Api.Application.Services;

public interface ITicketService
{
    Task<Ticket> CreateTicketAsync(CreateTicketRequest request);
}