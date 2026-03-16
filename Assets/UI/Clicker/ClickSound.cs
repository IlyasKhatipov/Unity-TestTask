using UnityEngine;

public class ClickSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    public void Play()
    {
        audioSource.Play();
    }
}