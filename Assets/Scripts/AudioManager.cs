using UnityEngine;

// Put this on _CoreSystems so the music and effects persist between scenes.
[DisallowMultipleComponent]
[DefaultExecutionOrder(-100)]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Background Music")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip pickupClip;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private AudioClip respawnClip;
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] private AudioClip levelClearClip;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float resultVolume = 0.8f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioSource resultSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        // AudioSources are 2D. Multiple effects can overlap, while the
        // result source can interrupt its own previous game-over/clear cue.
        musicSource = CreateSource(true, musicVolume);
        sfxSource = CreateSource(false, 1f);
        resultSource = CreateSource(false, resultVolume);

        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    private AudioSource CreateSource(bool loop, float volume)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.loop = loop;
        source.volume = volume;
        return source;
    }

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }

    public void PlayJump() => PlayEffect(jumpClip);
    public void PlayPickup() => PlayEffect(pickupClip);
    public void PlayDeath() => PlayEffect(deathClip);
    public void PlayRespawn() => PlayEffect(respawnClip);

    public void PlayGameOver() => PlayResult(gameOverClip);
    public void PlayLevelClear() => PlayResult(levelClearClip);

    private void PlayResult(AudioClip clip)
    {
        if (musicSource != null)
        {
            musicSource.Pause();
        }

        if (clip == null || resultSource == null)
        {
            return;
        }

        resultSource.Stop();
        resultSource.clip = clip;
        resultSource.Play();
    }

    public void ResumeGameplayMusic()
    {
        if (resultSource != null)
        {
            resultSource.Stop();
        }

        if (musicSource != null && musicSource.clip != null)
        {
            musicSource.UnPause();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
