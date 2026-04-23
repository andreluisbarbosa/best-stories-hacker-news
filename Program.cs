using BestStoriesApi.Services;
using BestStoriesApi.Models; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<HackerNewsService>();
builder.Services.AddMemoryCache();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/best-stories/{n}", async (int n, HackerNewsService service) =>
{
    if (n <= 0) return Results.BadRequest("N deve ser maior que zero.");
    var stories = await service.GetBestStoriesAsync(n);
    return Results.Ok(stories);
});

app.Run();