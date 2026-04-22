var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok(new { Status = "Healthy" }));

// Example endpoint demonstrating the layered architecture pattern.
// In a real application, inject IExampleService and call application layer methods.
app.MapGet("/api/example/{message}", (string message) =>
{
    return Results.Ok(new
    {
        Success = true,
        Message = $"Received: {message}",
        Timestamp = DateTime.UtcNow
    });
});

app.Run();
