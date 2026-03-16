using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ApiClient
{
    public async UniTask<string> Get(string url)
    {
        Debug.Log("REQUEST API: " + url);

        using (var request = UnityWebRequest.Get(url))
        {
            request.SetRequestHeader("User-Agent", "UnityClient");
            request.SetRequestHeader("Accept", "application/json");

            await request.SendWebRequest().ToUniTask();

            Debug.Log("REQUEST RESULT: " + request.result);

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(request.error);
                return null;
            }

            Debug.Log("RESPONSE RECEIVED");

            return request.downloadHandler.text;
        }
    }
}