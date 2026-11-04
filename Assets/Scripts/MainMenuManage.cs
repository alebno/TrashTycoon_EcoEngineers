using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Paneles de Interfaz")]
    [SerializeField] private GameObject creditsPanel;

    // Carga la escena del juego ("GameScene")
    public void PlayGame()
    {
        PlayButtonClick();
        SceneManager.LoadScene("GameScene");
    }

    private void Start()
    {
        if (AudioManager.Instance != null && AudioManager.Instance.menuMusic != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.menuMusic);
        }
    }

    // Muestra el panel con la informacion pedagogica y creditos
    public void OpenCredits()
    {
        PlayButtonClick();
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(true);
        }
    }

    // Oculta el panel de creditos
    public void CloseCredits()
    {
        PlayButtonClick();
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(false);
        }
    }

    // Cierra la aplicacion (funciona en el juego compilado y en el editor)
    public void QuitGame()
    {
        PlayButtonClick();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    // Metodo de ayuda para el sonido
private void PlayButtonClick()
{
    if (AudioManager.Instance != null && AudioManager.Instance.clickClip != null)
    {
        AudioManager.Instance.PlaySfx(AudioManager.Instance.clickClip);
    }
}
}