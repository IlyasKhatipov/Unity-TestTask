using UnityEngine;

public class NavigationController : MonoBehaviour
{
    [SerializeField] private CanvasGroup clickerScreen;
    [SerializeField] private CanvasGroup weatherScreen;
    [SerializeField] private CanvasGroup dogsScreen;

    private CanvasGroup _currentScreen;

    private void Start()
    {
        ShowClicker();
    }

    public void ShowClicker()
    {
        SwitchScreen(clickerScreen);
    }

    public void ShowWeather()
    {
        SwitchScreen(weatherScreen);
    }

    public void ShowDogs()
    {
        SwitchScreen(dogsScreen);
    }

    private void SwitchScreen(CanvasGroup newScreen)
    {
        if (_currentScreen != null)
        {
            Hide(_currentScreen);
        }

        Show(newScreen);
        _currentScreen = newScreen;
    }

    private void Show(CanvasGroup screen)
    {
        screen.alpha = 1;
        screen.interactable = true;
        screen.blocksRaycasts = true;
        screen.gameObject.SetActive(true);
    }

    private void Hide(CanvasGroup screen)
    {
        screen.alpha = 0;
        screen.interactable = false;
        screen.blocksRaycasts = false;
        screen.gameObject.SetActive(false);
    }
}