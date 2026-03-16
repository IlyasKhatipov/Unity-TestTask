using UnityEngine;
using Zenject;

public class ClickerView : MonoBehaviour
{
    private ClickerPresenter _presenter;

    [SerializeField] private ButtonVFX vfx;
    [SerializeField] private ClickSound sound;
    [SerializeField] private CoinSpawner coinSpawner;

    [Inject]
    public void Construct(ClickerPresenter presenter)
    {
        _presenter = presenter;
    }

    private void Start()
    {
        _presenter.OnClickPerformed += PlayFeedback;
    }

    public void OnClick()
    {
        _presenter.Click();
    }

    private void PlayFeedback()
    {
        vfx.Play();
        sound.Play();
        coinSpawner.Spawn(transform.position);
    }
}