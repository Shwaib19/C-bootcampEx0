namespace WebApplication1;

public interface IWeatherServiceInterzoid
{
    Task<InterzoidWeatherForecast> GetInterzoidForecast(string ville);
}