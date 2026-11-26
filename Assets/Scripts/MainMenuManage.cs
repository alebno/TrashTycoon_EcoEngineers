using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public static bool openCreditsOnLoad = false;

    [Header("Paneles de Interfaz")]
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private GameObject darkBackground;

    private void Start()
    {
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (instructionsPanel != null) instructionsPanel.SetActive(false);
        if (darkBackground != null) darkBackground.SetActive(false);

        if (AudioManager.Instance != null && AudioManager.Instance.menuMusic != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.menuMusic);
        }

        if (openCreditsOnLoad)
        {
            openCreditsOnLoad = false;
            if (creditsPanel != null) creditsPanel.SetActive(true);
            if (darkBackground != null) darkBackground.SetActive(true);
        }
    }

    public void PlayGame()
    {
        PlayButtonClick();
        SceneManager.LoadScene("GameScene");
    }

    public void OpenCredits()
    {
        PlayButtonClick();
        if (creditsPanel != null) creditsPanel.SetActive(true);
        if (darkBackground != null) darkBackground.SetActive(true);
    }

    public void CloseCredits()
    {
        PlayButtonClick();
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (darkBackground != null) darkBackground.SetActive(false);
    }

    public void OpenInstructions()
    {
        PlayButtonClick();
        if (instructionsPanel != null) instructionsPanel.SetActive(true);
        if (darkBackground != null) darkBackground.SetActive(true);
    }

    public void CloseInstructions()
    {
        PlayButtonClick();
        if (instructionsPanel != null) instructionsPanel.SetActive(false);
        if (darkBackground != null) darkBackground.SetActive(false);
    }

    public void QuitGame()
    {
        PlayButtonClick();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    private void PlayButtonClick()
    {
        if (AudioManager.Instance != null && AudioManager.Instance.clickClip != null)
        {
            AudioManager.Instance.PlaySfx(AudioManager.Instance.clickClip);
        }
    }
}