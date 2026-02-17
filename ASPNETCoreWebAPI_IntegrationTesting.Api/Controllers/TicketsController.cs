using ASPNETCoreWebAPI_IntegrationTesting.Api.Application.Services;
using ASPNETCoreWebAPI_IntegrationTesting.Api.Dtos.Tickets;
using Microsoft.AspNetCore.Mvc;

namespace ASPNETCoreWebAPI_IntegrationTesting.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var result = new List<TicketDto>
        {
            new(Id: Guid.NewGuid(), 
                Title: "Lorem ipsum dolor", 
                Description: "Lorem ipsum dolor", 
                CreatedAt: DateTime.UtcNow)
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult> Post(CreateTicketDto createdTicketDto)
    {
        var ticket = await _ticketService.CreateTicketAsync(
         new CreateTicketRequest(
             Title: createdTicketDto.Title,
             Description: createdTicketDto.Description
         ));

        var result = new TicketDto(
            Id: ticket.Id,
            Title: ticket.Title,
            Description: ticket.Description,
            CreatedAt: ticket.CreatedAt);

        return Created("", result);
    }
}
