using CostY.AIService.API.Contracts;
using CostY.AIService.API.Extensions;
using CostY.AIService.API.Options;
using CostY.AIService.API.Services.Implementation.AI;
using CostY.AIService.API.Services.Interfaces.AI;
using CostY.AIService.Messaging.Services;
using CostY.Messaging.Contracts.Options;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.ConfigureCustomOptions(builder.Configuration)
    .AddMessaging(builder.Configuration)
    .AddKernel(builder.Configuration)
    .RegisterCustomServices();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("All", policy =>
    {
        policy.AllowAnyHeader()
        .AllowAnyMethod()
        .AllowAnyOrigin();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("All");

app.MapPost("/parseVoice", async (IFormFile audioFile, ISpeechToTextService sttService) =>
{
    var response = await sttService.TranscribeAsync(audioFile, "ggml-small.bin");

    return Results.Ok(response);
}).DisableAntiforgery();

app.MapGet("/categories", async ([FromServices] CategoriesRequester requester) =>
{
    var categories = await requester.RequestAsync();

    return Results.Ok(categories);
});

app.MapGet("/parseText", async ([FromQuery] string userInput, [FromServices] IParserService parser) =>
{
    var response = await parser.ParseAsync(userInput);
    return Results.Ok(response);
});

app.Run();
