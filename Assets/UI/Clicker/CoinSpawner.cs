using UnityEngine;
using Cysharp.Threading.Tasks;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private CoinAnimation coinPrefab;

    public void Spawn(Vector3 position)
    {
        var coin = Instantiate(coinPrefab, transform);

        coin.GetComponent<RectTransform>().position = position;

        coin.gameObject.SetActive(true);

        coin.Play().Forget();
    }
}