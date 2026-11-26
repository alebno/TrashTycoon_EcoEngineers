using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameHUDManager : MonoBehaviour
{
    public static GameHUDManager Instance { get; private set; }

    [Header("Textos del HUD")]
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private TMP_Text objectiveText;

    [Header("Paneles")]
    [SerializeField] private GameObject missionCompletePanel;
    [SerializeField] private GameObject darkBackground;

    [Header("Meta y Siguiente Nivel")]
    [SerializeField] private int totalRequired = 5;
    [SerializeField] private string nextSceneName = "MainMenu"; // Luego la cambiaremos a "Level2"

    private int currentCollected = 0;
    private bool talkedToNima = false;
    private bool readCartel = false;
    private bool readCanecas = false;
    private bool isMissionComplete = false;
    private float completeCooldown = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (missionCompletePanel != null) missionCompletePanel.SetActive(false);
        if (darkBackground != null) darkBackground.SetActive(false);

        UpdateHUD();

        if (AudioManager.Instance != null && AudioManager.Instance.levelMusic != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.levelMusic);
        }
    }

    private void Update()
    {
        if (isMissionComplete)
        {
            if (completeCooldown > 0f) completeCooldown -= Time.deltaTime;
            else if (Input.GetKeyDown(KeyCode.E)) SceneManager.LoadScene(nextSceneName);
        }
    }

    public void SetDarkBackground(bool active)
    {
        if (darkBackground != null)
        {
            // Si la mision ya se completo, no apagar el fondo oscuro
            if (isMissionComplete && !active) return;
            darkBackground.SetActive(active);
        }
    }

    public void MarkNimaTalked()
    {
        talkedToNima = true;
        UpdateHUD();
    }

    public void MarkInfoRead(InteractableObject.InfoType type)
    {
        if (type == InteractableObject.InfoType.Cartel) readCartel = true;
        else if (type == InteractableObject.InfoType.Canecas) readCanecas = true;
        UpdateHUD();
    }

    public void AddCollectible(int amount)
    {
        if (isMissionComplete) return;

        currentCollected += amount;
        UpdateHUD();

        if (currentCollected >= totalRequired)
        {
            isMissionComplete = true;
            completeCooldown = 0.5f;

            if (AudioManager.Instance != null && AudioManager.Instance.missionCompleteClip != null)
            {
                AudioManager.Instance.PlaySfx(AudioManager.Instance.missionCompleteClip);
            }

            SetDarkBackground(true);
            if (missionCompletePanel != null) missionCompletePanel.SetActive(true);
        }
    }

    private void UpdateHUD()
    {
        if (counterText != null)
        {
            counterText.text = $"{currentCollected} / {totalRequired}";
        }

        if (objectiveText != null)
        {
            if (!talkedToNima)
            {
                // Paso 1: Antes de hablar con Nima
                objectiveText.text = "<color=#1E293B>[ ] Acercate a tu compañera Nima (derecha) y pulsa [E]</color>";
            }
            else
            {
                // Paso 2: Casillas que cambian a verde oscuro (#15803D) y [X] al completarse
                string cColor = readCartel ? "#15803D" : "#1E293B";
                string cBox = readCartel ? "[X]" : "[ ]";

                string bColor = readCanecas ? "#15803D" : "#1E293B";
                string bBox = readCanecas ? "[X]" : "[ ]";

                string rColor = (currentCollected >= totalRequired) ? "#15803D" : "#1E293B";
                string rBox = (currentCollected >= totalRequired) ? "[X]" : "[ ]";

                objectiveText.text = $"<color={cColor}>{cBox} Lee el Cartel</color>   <color={bColor}>{bBox} Lee Canecas</color>   <color={rColor}>{rBox} Recoge {currentCollected}/{totalRequired} residuos</color>";
            }
        }
    }
}