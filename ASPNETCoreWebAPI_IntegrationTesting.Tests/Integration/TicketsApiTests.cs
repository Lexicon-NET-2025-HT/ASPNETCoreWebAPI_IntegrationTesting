using ASPNETCoreWebAPI_IntegrationTesting.Api.Dtos.Tickets;
using ASPNETCoreWebAPI_IntegrationTesting.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace ASPNETCoreWebAPI_IntegrationTesting.Tests.Integration;

public class TicketsApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public TicketsApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    // TODO: Lägg till vårt första test
    // Hämta ärenden 
    // GET /api/tickets
    // Action_WhenCondition_ShouldResult
    // Azure Board, Atlassian Jira, ...

    [Fact]
    public async Task GetAll_WhenTicketsExist_ShouldReturn200AndTickets()
    {
        // Act

        // GET /api/tickets
        var response = await _client.GetAsync("/api/tickets");

        // Assert

        // Verifiera att statuskod är 200 OK
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Läs och deserialisera JSON
        var tickets = await response.Content
          .ReadFromJsonAsync<IList<TicketDto>>();

        // Verifiera att vi fick tillbaka minst 1 ticket
        Assert.NotNull(tickets);
        Assert.NotEmpty(tickets);

        // Verifiera att denna ticket har Id, Name, Description, CreatedAt
        var ticket = tickets!.First();

        Assert.NotEqual(Guid.Empty, ticket.Id);
        Assert.False(string.IsNullOrWhiteSpace(ticket.Title));
        Assert.False(string.IsNullOrWhiteSpace(ticket.Description));
        Assert.NotEqual(default, ticket.CreatedAt);
    }

    [Fact]
    public async Task Post_WhenValid_ShouldCreateTicket_AndGetAllShouldIncludeIt()
    {
        // Arrange
        var newTicket = new CreateTicketDto(
            Title: "Lorem ipsum dolor",
            Description: "Lorem ipsum dolor");

        // Act
        var response = await _client.PostAsJsonAsync("/api/tickets", newTicket);

        // Assert

        // Verifiera att vi får statuskod 201 Created
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        // Verifiera att vi får ticket tillbaka
        var createdTicket = await response.Content
            .ReadFromJsonAsync<TicketDto>();

        Assert.NotNull(createdTicket);

        // Verifiera att Id, Title, Description och CreatedAt är satt
        Assert.NotEqual(Guid.Empty, createdTicket!.Id);
        Assert.Equal(newTicket.Title, createdTicket.Title);
        Assert.Equal(newTicket.Description, createdTicket.Description);
        Assert.NotEqual(default, createdTicket.CreatedAt);

        //// Act
        //var getResponse = await _client.GetAsync("/api/tickets");
        
        //Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        //var tickets = await getResponse.Content
        //  .ReadFromJsonAsync<List<TicketDto>>();

        //// Kontrollera att listan tickets innehåller ett objekt vars
        //// Id är samma som createdTicket.Id.
        //Assert.Contains(tickets!, t => t.Id == createdTicket.Id);
    }
}
