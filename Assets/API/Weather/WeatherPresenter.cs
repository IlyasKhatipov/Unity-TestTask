using Cysharp.Threading.Tasks;
using Zenject;
using System.Threading;
using System;

public class WeatherPresenter
{
    private const string REQUEST_ID = "weather";

    private WeatherService _weatherService;
    private RequestQueue _queue;

    private CancellationTokenSource _cts;

    public event Action<Period> OnWeatherLoaded;

    [Inject]
    public WeatherPresenter(
        WeatherService weatherService,
        RequestQueue queue)
    {
        _weatherService = weatherService;
        _queue = queue;
    }

    public void StartWeather()
    {
        _cts = new CancellationTokenSource();
        WeatherLoop(_cts.Token).Forget();
    }

    public void StopWeather()
    {
        _cts?.Cancel();

        _queue.Remove(REQUEST_ID);
    }

    private async UniTaskVoid WeatherLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            _queue.Enqueue(REQUEST_ID, async () =>
            {
                var weather = await _weatherService.GetWeather();

                OnWeatherLoaded?.Invoke(weather);
            });

            await UniTask.Delay(5000, cancellationToken: token);
        }
    }
}