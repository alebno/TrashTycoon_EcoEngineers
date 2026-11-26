using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mezclador Principal")]
    [SerializeField] private AudioMixer mixer;

    [Header("Fuentes de Audio")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Musica para cada Escena")]
    public AudioClip levelMusic;
    public AudioClip menuMusic;
    public AudioClip forestMusic;   // Nivel 1 / Tutorial (GameScene)
    public AudioClip factoryMusic;  // Nivel 2 / Planta Industrial (Level2)
    public AudioClip levelBMusic;   // Nivel del Bosque (LevelB)
    public AudioClip reefMusic;     // Nivel 3 / Costa Arrecife (Level3)

    [Header("Efectos de Sonido Globales (SFX)")]
    public AudioClip clickClip;
    public AudioClip jumpClip;
    public AudioClip collectClip;
    public AudioClip correctClip;
    public AudioClip wrongClip;
    public AudioClip missionCompleteClip;
    public AudioClip gameOverClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void Start()
    {
        ApplySceneMusic(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplySceneMusic(scene.name);
    }

    public void ApplySceneMusic(string sceneName)
    {
        AudioClip targetClip = null;

        if (sceneName == "MainMenu")
        {
            targetClip = menuMusic;
        }
        else if (sceneName == "GameScene" || sceneName == "Level1")
        {
            targetClip = forestMusic != null ? forestMusic : levelMusic;
        }
        else if (sceneName == "Level2")
        {
            targetClip = factoryMusic != null ? factoryMusic : levelMusic;
        }
        else if (sceneName == "LevelB")
        {
            targetClip = levelBMusic != null ? levelBMusic : levelMusic;
        }
        else if (sceneName == "Level3")
        {
            targetClip = reefMusic != null ? reefMusic : levelMusic;
        }
        else
        {
            targetClip = levelMusic;
        }

        if (targetClip != null)
        {
            PlayMusic(targetClip);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySfx(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void SetMusicVolume(float v)
    {
        if (mixer != null)
            mixer.SetFloat("MusicVol", Mathf.Log10(Mathf.Clamp(v, 0.0001f, 1f)) * 20f);
    }

    public void SetSfxVolume(float v)
    {
        if (mixer != null)
            mixer.SetFloat("SfxVol", Mathf.Log10(Mathf.Clamp(v, 0.0001f, 1f)) * 20f);
    }
}