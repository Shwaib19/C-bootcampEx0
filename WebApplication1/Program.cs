using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;
using WebApplication1;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//je sais pas si c'est normale  mais quand je laisse la ligne 12 sans commentaire ca marche pas
//builder.Services.AddScoped<IWeatherService,LocalWeatherService>();
builder.Services.AddScoped<IWeatherServiceInterzoid, ApiWeatherService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();


string GetSummary(int tempC)
{
    string summary;
    switch (tempC)
    {
        case < 0:
            summary = "Freezing";
            break;
        case < 15:
            summary = "Bracing";
            break;
        case < 18:
            summary = "Chilly";
            break;
        case < 20:
            summary = "Cool";
            break;
        case < 23:
            summary = "Mild";
            break;
        case < 25:
            summary = "Warm";
            break;
        case < 27:
            summary = "Balmy";
            break;
        case < 30:
            summary = "Hot";
            break;
        case < 35:
            summary = "Sweltering";
            break;
        
        default:
                summary = "Scorching";
            break;

    }
    return summary;
}

WeatherForecast Create(int index)
{
    var tempc = Random.Shared.Next(-20, 55);
    return new WeatherForecast
            
    (
        DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
        tempc,
        GetSummary(tempc)
    );
}

List<WeatherForecast> GetWeatherForecast(int nbjours = 5)
{
    var forecast = Enumerable.Range(1, nbjours).Select(Create
        )
        .ToArray();
    return forecast.ToList();
}

app.MapGet("/weatherforecast", () =>
    {
        return GetWeatherForecast();   
    })
    .WithName("GetWeatherForecast");

app.MapGet("v1/weatherforecast", (string ville, int nbjours, [FromServices] IWeatherService service) =>
        service.GetForecast(ville, nbjours)
    )
    .WithName("GetWeatherForecast2");

app.MapGet("v2/weatherforecast", (string ville, [FromServices] IWeatherServiceInterzoid service) =>
        service.GetInterzoidForecast(ville)
    )
    .WithName("GetInterzoidWeatherForecast");

app.Run();

public record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

// Voila la classe que j'ai creer pour l'exercice
// j'ai creer une interface WeatherServiceInterzoid 
// tout le reste se deroule le ApiWeatherService
public record InterzoidWeatherForecast(string TempF, string TempC, string Weather, string WindSpeed, string WindDir );
