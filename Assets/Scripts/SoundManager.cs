using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] AudioSource sfxSource;
    [Header("Sound Library")]
    [SerializeField] List<NamedAudioClip> sfxClips = new List<NamedAudioClip>();


    Dictionary<string, NamedAudioClip> sfxLookup;
 

    void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Ensure we have at least one AudioSource for SFX
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        BuildLookups();
    }

    void BuildLookups()
    {
        sfxLookup = new Dictionary<string, NamedAudioClip>();
        foreach (var sfx in sfxClips)
        {
            if (sfx != null && !string.IsNullOrEmpty(sfx.id) && sfx.clip != null)
            {
                if (!sfxLookup.ContainsKey(sfx.id))
                {
                    sfxLookup.Add(sfx.id, sfx);
                }
                else
                {
                    Debug.LogWarning("Duplicate SFX ID in SoundManager: " + sfx.id);
                }
            }
        }
    }

    // ----------------- PUBLIC API -----------------

    public void PlaySFX(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            Debug.LogWarning("PlaySFX called with empty id.");
            return;
        }

        if (sfxLookup == null) BuildLookups();

        if (!sfxLookup.TryGetValue(id, out var namedClip))
        {
            Debug.LogWarning("No SFX with id '" + id + "' found in SoundManager.");
            return;
        }

        sfxSource.PlayOneShot(namedClip.clip, namedClip.volume);
    }
}

[System.Serializable]
public class NamedAudioClip
{
    public string id;          // e.g. "key_red_pickup", "door_open_heavy"
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
}
