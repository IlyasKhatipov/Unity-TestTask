using Zenject;
using UnityEngine;

public class ProjectInstaller : MonoInstaller
{
    [SerializeField] private ClickerConfig clickerConfig;

    public override void InstallBindings()
    {
        Container.Bind<ClickerConfig>().FromInstance(clickerConfig).AsSingle();

        Container.Bind<EnergyService>().AsSingle();
        Container.Bind<CurrencyService>().AsSingle();
        Container.Bind<ClickerPresenter>().AsSingle();
        Container.Bind<RequestQueue>().AsSingle();
        Container.Bind<ApiClient>().AsSingle();
        Container.Bind<WeatherPresenter>().AsSingle();
        Container.Bind<WeatherService>().AsSingle();
        Container.Bind<WeatherIconLoader>().AsSingle();
        Container.Bind<DogService>().AsSingle();
        Container.Bind<DogsPresenter>().AsSingle();
    }
}