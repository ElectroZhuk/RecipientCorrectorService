using Api.Endpoints.Recipients;
using Api.Endpoints.Rules;
using Api.Exceptions;
using Application;
using FluentValidation;
using Infrastructure;
using Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly, includeInternalTypes: true);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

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

app.UseExceptionHandler();

app.Run();