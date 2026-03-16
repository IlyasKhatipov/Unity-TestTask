using Cysharp.Threading.Tasks;
using Zenject;
using UnityEngine;

public class WeatherService
{
    private ApiClient _api;

    private const string url =
        "https://api.weather.gov/gridpoints/TOP/32,81/forecast";

    [Inject]
    public WeatherService(ApiClient api)
    {
        _api = api;
    }

    public async UniTask<Period> GetWeather()
    {
        var json = await _api.Get(url);

        var data = JsonUtility.FromJson<WeatherResponse>(json);

        return data.properties.periods[0];
    }
}