using Zenject;
using Cysharp.Threading.Tasks;
using System;

public class ClickerPresenter
{
    private EnergyService _energy;
    private CurrencyService _currency;
    private ClickerConfig _config;

    public event Action OnClickPerformed;

    [Inject]
    public ClickerPresenter(
        EnergyService energy,
        CurrencyService currency,
        ClickerConfig config)
    {
        _energy = energy;
        _currency = currency;
        _config = config;

        StartAutoClicker().Forget();
    }

    public void Click()
    {
        if (_energy.TrySpend(_config.clickEnergyCost))
        {
            _currency.Add(_config.clickReward);

            OnClickPerformed?.Invoke();
        }
    }

    private async UniTaskVoid StartAutoClicker()
    {
        while (true)
        {
            await UniTask.Delay(_config.autoClickInterval * 1000);

            Click();
        }
    }
}