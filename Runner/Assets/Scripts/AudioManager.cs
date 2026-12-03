using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public AudioClip backgroundMusic;
    [Range(0f, 1f)] public float volume = 1f;

    static AudioManager instance;
    AudioSource audioSource;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.volume = Mathf.Clamp01(volume);
        audioSource.spatialBlend = 0f;
        audioSource.clip = backgroundMusic;

        if (backgroundMusic != null)
        {
            audioSource.Play();
        }
    }
}
