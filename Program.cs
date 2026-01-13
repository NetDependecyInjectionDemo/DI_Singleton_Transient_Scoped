using DI_Singleton_Transient_Scoped;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddTransient<IMyService,MyService>();
builder.Services.AddScoped<IMyServiceScoped, MyServiceScoped>();
builder.Services.AddSingleton<IMyServiceSingleton,MyServiceSingleton>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/Transient", ([FromServices]IMyService myService1, [FromServices]IMyService myService2) =>
{
    var obj = new
    {
        service1 = myService1.Id,
        service2 = myService2.Id
    };

    return obj;


}).WithDescription("Transient").WithName("Transient");


app.MapGet("/Scoped", ([FromServices] IMyServiceScoped myService1, [FromServices] IMyServiceScoped myService2) =>
{
    var obj = new
    {
        service1 = myService1.Id,
        service2 = myService2.Id
    };

    return obj;


}).WithDescription("Scoped").WithName("Scoped");

app.MapGet("/Singleton", ([FromServices] IMyServiceSingleton myService1, [FromServices] IMyServiceSingleton myService2) =>
{
    var obj = new
    {
        service1 = myService1.Id,
        service2 = myService2.Id
    };

    return obj;


}).WithDescription("Singleton").WithName("Singleton");


app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
