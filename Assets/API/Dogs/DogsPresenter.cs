using Cysharp.Threading.Tasks;
using Zenject;
using System;
using System.Threading;
using UnityEngine;

public class DogsPresenter
{
    private const string BREEDS_REQUEST = "breeds";
    private const string FACT_REQUEST = "fact";

    private DogService _service;
    private RequestQueue _queue;

    private CancellationTokenSource _cts;

    public event Action<DogBreedData[]> OnBreedsLoaded;
    public event Action<string, string> OnFactLoaded;

    private DogBreedData _currentBreed;

    [Inject]
    public DogsPresenter(DogService service, RequestQueue queue)
    {
        _service = service;
        _queue = queue;
    }

    public void LoadBreeds()
    {
        Debug.Log("LOAD BREEDS");

        _queue.Enqueue("breeds", async () =>
        {
            try
            {
                Debug.Log("REQUEST START");

                var breeds = await _service.GetBreeds();

                Debug.Log("BREEDS RECEIVED " + breeds.Length);

                OnBreedsLoaded?.Invoke(breeds);
            }
            catch (System.Exception e)
            {
                Debug.LogError(e);
            }
        });
    }

    public void SelectBreed(DogBreedData breed)
    {
        _queue.Remove(FACT_REQUEST);

        _queue.Enqueue(FACT_REQUEST, async () =>
        {
            var fullBreed = await _service.GetBreed(breed.id);

            OnFactLoaded?.Invoke(
                fullBreed.attributes.name,
                fullBreed.attributes.description
            );
        });
    }

    public void CancelAll()
    {
        _queue.Remove(BREEDS_REQUEST);
        _queue.Remove(FACT_REQUEST);

        _cts?.Cancel();
    }
}