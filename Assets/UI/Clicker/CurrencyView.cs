using TMPro;
using UnityEngine;
using Zenject;

public class CurrencyView : MonoBehaviour
{
    [Inject] CurrencyService currency;

    [SerializeField] TMP_Text text;

    void Start()
    {
        UpdateCurrency(currency.Currency);
        currency.OnCurrencyChanged += UpdateCurrency;
    }

    void UpdateCurrency(int value)
    {
        text.text = "Coins: " + value;
    }
}