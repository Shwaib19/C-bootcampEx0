namespace WebApplication1;

public class LocalWeatherService : IWeatherService
{
    private string[] _cities = new[]
    {
        "Paris", "Londres", "Ouagadougou"
    };
    
    public List<WeatherForecast> GetForecast(string ville, int nbjours)
    {
        
            foreach (var city in _cities) {
                if (city.Equals(ville, StringComparison.InvariantCultureIgnoreCase))
                {
                    return GetWeatherForecast(nbjours);
                }
            };
        
            return null;
        
    }
    private List<WeatherForecast> GetWeatherForecast(int nbjours){
        var forecast = Enumerable.Range(1, nbjours).Select(Create
            )
            .ToArray();
        return forecast.ToList();
    }
    
    private WeatherForecast Create(int index)
    {
        var tempc = Random.Shared.Next(-20, 55);
        return new WeatherForecast
            
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            tempc,
            GetSummary(tempc)
        );
    }
    
    private string GetSummary(int tempC)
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
    
}