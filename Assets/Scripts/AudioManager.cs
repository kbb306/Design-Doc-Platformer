using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource music;
    [SerializeField] private AudioSource sfx;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip pickup;
    [SerializeField] private AudioClip death;
    [SerializeField] private AudioClip respawn;
    [SerializeField] private AudioClip gameOver;
    [SerializeField] private AudioClip levelClear;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    public void PlayJump()
    {
        sfx.PlayOneShot(jump);
    }

    public void PlayPickup()
    {
        sfx.PlayOneShot(pickup);
    }

    public void PlayDeath()
    {
        sfx.PlayOneShot(death);
    }

    public void PlayRespawn()
    {
        sfx.PlayOneShot(respawn);
    }

    public void PlayGameOver()
    {
        music.Pause();
        sfx.Stop();
        sfx.PlayOneShot(gameOver);
    }

    public void PlayLevelClear()
    {
        music.Pause();
        sfx.Stop();
        sfx.PlayOneShot(levelClear);
    }

    public void ResumeMusic()
    {
        sfx.Stop();
        music.UnPause();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}