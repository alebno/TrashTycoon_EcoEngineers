using UnityEngine;
using UnityEngine.UI;

public class InteractableObject : MonoBehaviour
{
    public enum InfoType { Ninguno, Cartel, Canecas }

    [Header("Tipo de Objeto (Para el Objetivo HUD)")]
    [SerializeField] private InfoType objectType = InfoType.Ninguno;

    [Header("Aviso Flotante")]
    [SerializeField] private GameObject promptFloatingText;

    [Header("Panel e Imagen Informativa")]
    [SerializeField] private GameObject infoDisplayPanel;
    [SerializeField] private Image infoPanelImage;
    [SerializeField] private Sprite infoSprite;

    private bool isPlayerNearby = false;

    private void Start()
    {
        if (promptFloatingText != null) promptFloatingText.SetActive(false);
        if (infoDisplayPanel != null) infoDisplayPanel.SetActive(false);
    }

    private void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (infoDisplayPanel != null && infoDisplayPanel.activeSelf) ClosePanel();
            else OpenPanel();
        }
    }

    public void OpenPanel()
    {
        if (infoPanelImage != null && infoSprite != null) infoPanelImage.sprite = infoSprite;
        if (infoDisplayPanel != null) infoDisplayPanel.SetActive(true);
        if (promptFloatingText != null) promptFloatingText.SetActive(false);

        if (GameHUDManager.Instance != null)
        {
            GameHUDManager.Instance.SetDarkBackground(true);
            GameHUDManager.Instance.MarkInfoRead(objectType);
        }
    }

    public void ClosePanel()
    {
        if (infoDisplayPanel != null) infoDisplayPanel.SetActive(false);
        if (GameHUDManager.Instance != null) GameHUDManager.Instance.SetDarkBackground(false);
        if (promptFloatingText != null && isPlayerNearby) promptFloatingText.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            if (promptFloatingText != null && (infoDisplayPanel == null || !infoDisplayPanel.activeSelf))
                promptFloatingText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            if (promptFloatingText != null) promptFloatingText.SetActive(false);
            if (infoDisplayPanel != null) infoDisplayPanel.SetActive(false);
            if (GameHUDManager.Instance != null) GameHUDManager.Instance.SetDarkBackground(false);
        }
    }
}