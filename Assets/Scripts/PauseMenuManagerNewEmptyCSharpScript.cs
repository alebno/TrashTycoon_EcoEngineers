using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject darkBackground;

    [Header("Sliders de Volumen")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private bool isPaused = false;

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (darkBackground != null) darkBackground.SetActive(false);

        float savedMusic = PlayerPrefs.GetFloat("SavedMusicVol", 0.8f);
        float savedSfx = PlayerPrefs.GetFloat("SavedSfxVol", 0.8f);

        if (musicSlider != null)
        {
            musicSlider.value = savedMusic;
            musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSfx;
            sfxSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
        }

        OnMusicVolumeChanged(savedMusic);
        OnSfxVolumeChanged(savedSfx);
    }

    private void Update()
    {
        // Se activa al presionar la tecla Escape (Esc)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Congela el tiempo del juego
        if (darkBackground != null) darkBackground.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Reanuda el juego
        if (pausePanel != null) pausePanel.SetActive(false);
        if (darkBackground != null) darkBackground.SetActive(false);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void OnMusicVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("SavedMusicVol", value);
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(value);
    }

    public void OnSfxVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("SavedSfxVol", value);
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSfxVolume(value);
    }
}