using System.Text.Json;

namespace WebApplication1;

public class ApiWeatherService : IWeatherServiceInterzoid
{
    private string url = "https://api.interzoid.com/getglobalweather";
    private string apiKey = "d0e93262c7c29b5b2e4591f0bb220588";

    //Comme ya une seule prevision qui est envoyé donc j'ia decidé de gardé ca simple
    
     public async Task<InterzoidWeatherForecast> GetInterzoidForecast(string ville)
    {
        string requestUrl = url +"?license="+apiKey+"&location="+ville;
        using var client = new HttpClient();
        string result = await client.GetStringAsync(new Uri(requestUrl));
        using JsonDocument doc = JsonDocument.Parse(result);
        JsonElement root = doc.RootElement;
        string TempF = root.GetProperty("TempF").GetString();
        string TempC = root.GetProperty("TempC").GetString();
        string Weather = root.GetProperty("Weather").GetString();
        string WindSpeed = root.GetProperty("WindSpeed").GetString();
        string WindDir = root.GetProperty("WindDir").GetString();
        InterzoidWeatherForecast weatherForecast = new InterzoidWeatherForecast(TempF ,TempC, Weather, WindSpeed, WindDir);
        return weatherForecast;
    }
    
    
}