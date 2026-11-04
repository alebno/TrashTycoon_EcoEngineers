using UnityEngine;
using TMPro;

public class GameHUDManager : MonoBehaviour
{
    public static GameHUDManager Instance { get; private set; }

    [Header("Textos del HUD")]
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private GameObject missionCompletePanel;

    [Header("Meta")]
    [SerializeField] private int totalRequired = 5;
    private int currentCollected = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateHUD();

        if (missionCompletePanel != null) 
            missionCompletePanel.SetActive(false);
        
        // Poner la musica del nivel suave
        if (AudioManager.Instance != null && AudioManager.Instance.levelMusic != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.levelMusic);
        }
    }

    public void AddCollectible(int amount)
    {
        currentCollected += amount;
        UpdateHUD();

        // Cuando llega a 5 o mas:
        if (currentCollected >= totalRequired)
        {
            // 1. Disparar el sonido de victoria
            if (AudioManager.Instance != null && AudioManager.Instance.missionCompleteClip != null)
            {
                AudioManager.Instance.PlaySfx(AudioManager.Instance.missionCompleteClip);
            }

            // 2. Encender el cartel de mision cumplida
            if (missionCompletePanel != null) 
            {
                missionCompletePanel.SetActive(true);
            }
        }
    }

    private void UpdateHUD()
    {
        if (counterText != null)
        {
            counterText.text = $"Residuos: {currentCollected} / {totalRequired}";
        }
    }
}