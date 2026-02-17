using ASPNETCoreWebAPI_IntegrationTesting.Api.Application.Repositories;
using ASPNETCoreWebAPI_IntegrationTesting.Api.Application.Services;
using ASPNETCoreWebAPI_IntegrationTesting.Api.Infrastructure.Persistance;
using ASPNETCoreWebAPI_IntegrationTesting.Api.Infrastructure.Repositories;
using ASPNETCoreWebAPI_IntegrationTesting.Api.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<ITicketService, TicketService>();

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
