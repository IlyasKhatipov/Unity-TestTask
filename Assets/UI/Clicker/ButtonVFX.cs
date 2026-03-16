using UnityEngine;

public class ButtonVFX : MonoBehaviour
{
    [SerializeField] private ParticleSystem particles;

    public void Play()
    {
        particles.Play();

        transform.localScale = Vector3.one * 0.9f;
        Invoke(nameof(ResetScale), 0.1f);
    }

    void ResetScale()
    {
        transform.localScale = Vector3.one;
    }
}