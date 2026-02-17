namespace ASPNETCoreWebAPI_IntegrationTesting.Api.Dtos.Tickets;

public record TicketDto(
    Guid Id, 
    string Title, 
    string Description, 
    DateTime CreatedAt);
