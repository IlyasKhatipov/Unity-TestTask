using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;

public class WeatherIconLoader
{
    public async UniTask<Sprite> Load(string url)
    {
        var request = UnityWebRequestTexture.GetTexture(url);

        await request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);
            return null;
        }

        var texture = DownloadHandlerTexture.GetContent(request);

        return Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            Vector2.one * 0.5f);
    }
}