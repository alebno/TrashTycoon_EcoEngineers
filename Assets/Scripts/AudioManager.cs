using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Fuentes de Audio")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Mezclador")]
    [SerializeField] private AudioMixer mixer;

    [Header("Efectos de Sonido (SFX)")]
    public AudioClip clickClip;
    public AudioClip collectClip;
    public AudioClip jumpClip;
    public AudioClip missionCompleteClip;

    [Header("Musica de Fondo")]
    public AudioClip menuMusic;
    public AudioClip levelMusic;

    private void Awake()
    {
        // Singleton para que no se corte al cambiar de escena
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource.clip == clip) return;
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySfx(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    // Controles de volumen para los sliders (Semana 2)
    public void SetMusicVolume(float v)
    {
        mixer.SetFloat("MusicVol", Mathf.Log10(Mathf.Clamp(v, 0.0001f, 1f)) * 20f);
    }

    public void SetSfxVolume(float v)
    {
        mixer.SetFloat("SfxVol", Mathf.Log10(Mathf.Clamp(v, 0.0001f, 1f)) * 20f);
    }
}