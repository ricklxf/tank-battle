using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sound Effects")]
    public AudioClip shootSound;
    public AudioClip explosionSound;
    public AudioClip brickBreakSound;
    public AudioClip powerUpSound;
    public AudioClip stageClearSound;
    public AudioClip gameOverSound;

    [Header("Music")]
    public AudioClip bgMusic;

    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    [Range(0f, 1f)] public float musicVolume = 0.5f;

    private AudioSource _musicSource;
    private AudioSource _sfxSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.volume = musicVolume;

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.volume = sfxVolume;
    }

    void Start()
    {
        if (bgMusic != null)
        {
            _musicSource.clip = bgMusic;
            _musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        _sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlayShoot() => PlaySFX(shootSound);
    public void PlayExplosion() => PlaySFX(explosionSound);
    public void PlayBrickBreak() => PlaySFX(brickBreakSound);
    public void PlayPowerUp() => PlaySFX(powerUpSound);
    public void PlayStageClear() => PlaySFX(stageClearSound);

    public void PlayGameOver()
    {
        _musicSource.Stop();
        PlaySFX(gameOverSound);
    }
}
