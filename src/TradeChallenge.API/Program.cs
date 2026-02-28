using TradeChallenge.Infrastructure.DependencyInjection;
using Microsoft.OpenApi;
using TradeChallenge.API.Endpoints;
using TradeChallenge.Application.Abstractions;
using TradeChallenge.Application.Accounts.Commands;
using TradeChallenge.Domain.Entities;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TradeChallenge API",
        Version = "v1",
        Description = "Minimal API for managing accounts in TradeChallenge",
    });
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


builder.Services.ConfigureMongo(builder.Configuration);
builder.Services.ConfigurePostgres(builder.Configuration);
builder.Services.ConfigureDb();

builder.Services.ConfigureKafkaProducer(builder.Configuration);

builder.Services.AddSingleton<ICommandHandler<CreateAccountCommand, Account>, CreateAccountCommandHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TradeChallenge API v1");
        c.RoutePrefix = string.Empty; 
    });
}

app.UseHttpsRedirection();
app.MapAccountEndpoints();
app.MapTransactionEndpoints();

await app.RunAsync();