using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance {get; private set;}
    [SerializeField] private AudioSource source;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        if (source == null)
        {
            source = GetComponent<AudioSource>();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void PlaySound(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null) return;
        source.PlayOneShot(clip, volumeScale);
    }

    public void PlayRandomSound(AudioClip[] clips, float volumeScale = 1f)
    {
        if (clips == null) return;
        AudioClip selected = clips[Random.Range(0, clips.Length)];
        PlaySound(selected, volumeScale);
        Debug.Log($"Sound Played: {selected.name}");
    }
}
