using UnityEngine;
using UnityEngine.UI;
using Zenject;
using Cysharp.Threading.Tasks;
using TMPro;

public class WeatherView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI weatherText;
    [SerializeField] private Image weatherIcon;

    private WeatherPresenter _presenter;
    private WeatherIconLoader _iconLoader;

    [Inject]
    public void Construct(
        WeatherPresenter presenter,
        WeatherIconLoader iconLoader)
    {
        _presenter = presenter;
        _iconLoader = iconLoader;
    }

    private void OnEnable()
    {
        _presenter.OnWeatherLoaded += UpdateWeather;
        _presenter.StartWeather();
    }

    private void OnDisable()
    {
        _presenter.OnWeatherLoaded -= UpdateWeather;
        _presenter.StopWeather();
    }

    private async void UpdateWeather(Period weather)
    {
        weatherText.text =
            $"Сегодня - {weather.temperature}{weather.temperatureUnit}";

        var sprite = await _iconLoader.Load(weather.icon);

        weatherIcon.sprite = sprite;
    }
}