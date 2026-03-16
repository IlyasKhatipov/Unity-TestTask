using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class DogItemView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Button button;

    private DogBreedData _breed;
    private Action<DogBreedData> _callback;

    public void Setup(DogBreedData breed, Action<DogBreedData> callback)
    {
        _breed = breed;
        _callback = callback;

        nameText.text = breed.attributes.name;

        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        _callback?.Invoke(_breed);
    }
}