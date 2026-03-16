using Cysharp.Threading.Tasks;
using Zenject;
using UnityEngine;
using Newtonsoft.Json;

public class DogService
{
    private ApiClient _api;

    private const string BREEDS_URL =
        "https://dogapi.dog/api/v2/breeds?page[number]=1&page[size]=10";

    private const string BREED_URL =
        "https://dogapi.dog/api/v2/breeds/";

    [Inject]
    public DogService(ApiClient api)
    {
        _api = api;
    }

    public async UniTask<DogBreedData[]> GetBreeds()
    {
        var json = await _api.Get(BREEDS_URL);

        Debug.Log(json);

        var result = JsonConvert.DeserializeObject<DogBreedsResponse>(json);

        return result.data;
    }

    public async UniTask<DogBreedData> GetBreed(string id)
    {
        var json = await _api.Get(BREED_URL + id);

        Debug.Log(json);

        var result = JsonConvert.DeserializeObject<DogBreedSingleResponse>(json);

        return result.data;
    }
}