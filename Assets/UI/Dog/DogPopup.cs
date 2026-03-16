using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DogPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI body;

    public void Show(string breed, string fact)
    {
        title.text = breed;
        body.text = fact;

        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}