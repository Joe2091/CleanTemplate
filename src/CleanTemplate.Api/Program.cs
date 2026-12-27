using CleanTemplate.Api.Extensions;
using CleanTemplate.Application;
using CleanTemplate.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    await app.Services.MigrateDatabaseAsync();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.MapControllers();
app.MapHealthEndpoints();

await app.RunAsync();
