using UnityEngine;
using Cysharp.Threading.Tasks;

public class CoinAnimation : MonoBehaviour
{
    private RectTransform rect;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    public async UniTask Play()
    {
        if (rect != null) 
        {
            Vector3 start = rect.anchoredPosition;
            Vector3 end = start + Vector3.up * 150;

            float time = 0;
            float duration = 0.5f;

            while (time < duration)
            {
                time += Time.deltaTime;

                rect.anchoredPosition = Vector3.Lerp(start, end, time / duration);

                await UniTask.Yield();
            }

            gameObject.SetActive(false);
        }
        
    }
}