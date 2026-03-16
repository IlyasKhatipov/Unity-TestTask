using System;

public class CurrencyService
{
    private int _currency;

    public int Currency => _currency;

    public event Action<int> OnCurrencyChanged;

    public void Add(int amount)
    {
        _currency += amount;

        OnCurrencyChanged?.Invoke(_currency);
    }
}