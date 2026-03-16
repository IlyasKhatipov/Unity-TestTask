using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class DogsView : MonoBehaviour
{
    [SerializeField] private Transform listRoot;
    [SerializeField] private DogItemView itemPrefab;
    [SerializeField] private GameObject loader;

    [SerializeField] private DogPopup popup;

    private DogsPresenter _presenter;

    [Inject]
    public void Construct(DogsPresenter presenter)
    {
        _presenter = presenter;
    }

    private void OnEnable()
    {
        loader.SetActive(true);

        _presenter.OnBreedsLoaded += ShowBreeds;
        _presenter.OnFactLoaded += ShowFact;
        Debug.Log("DOG SCREEN OPENED");
        _presenter.LoadBreeds();
    }

    private void OnDisable()
    {
        _presenter.OnBreedsLoaded -= ShowBreeds;
        _presenter.OnFactLoaded -= ShowFact;

        _presenter.CancelAll();
        ClearList();
    }

    private void ShowBreeds(DogBreedData[] breeds)
    {
        loader.SetActive(false);

        foreach (var breed in breeds)
        {
            var item = Instantiate(itemPrefab, listRoot);

            item.Setup(breed, OnBreedClicked);
        }
    }

    private void OnBreedClicked(DogBreedData breed)
    {
        loader.SetActive(true);

        _presenter.SelectBreed(breed);
    }

    private void ShowFact(string name, string fact)
    {
        loader.SetActive(false);

        popup.Show(name, fact);
    }

    private void ClearList()
    {
        foreach (Transform child in listRoot)
        {
            Destroy(child.gameObject);
        }
    }
}