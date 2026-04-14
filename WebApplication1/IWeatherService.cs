namespace WebApplication1;

public interface IWeatherService
{
    List<WeatherForecast>  GetForecast(string ville, int nbjours);
}