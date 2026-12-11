using Api.Endpoints.Recipients;
using Api.Endpoints.Rules;
using Application;
using Infrastructure;
using Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDockerDataAccess(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();
    scope.ApplyMigrations();
    scope.SeedDomainRules();
}

app.UseHttpsRedirection();

app.MapRecipientsEndpoints();
app.MapRulesEndpoints();

app.Run();