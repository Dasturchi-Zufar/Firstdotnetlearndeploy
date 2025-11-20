var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

int counter = 0;

app.UseDefaultFiles(); 
app.UseStaticFiles();

// API: counter oshirish
app.MapPost("/api/increment", () =>
{
    counter++;
    Console.WriteLine($"Counter: {counter}");
    return Results.Json(new { value = counter });
});

app.Run();
