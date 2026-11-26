using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public enum WasteCategory { Blanco, Verde, Negro, Rojo }

public class Level2Manager : MonoBehaviour
{
    public static Level2Manager Instance { get; private set; }

    [Header("Meta y Tiempo")]
    [SerializeField] private int targetClassified = 8;
    [SerializeField] private float timeLimit = 120f;
    [SerializeField] private int hintsLeft = 3;
    [SerializeField] private string nextSceneName = "Level3";

    [Header("Smog de Don Smog")]
    [SerializeField] private CanvasGroup smogOverlay;
    [SerializeField] private float smogPerMistake = 25f;
    [SerializeField] private float smogHealOnCorrect = 10f;

    [Header("Textos del HUD (4 Cajitas)")]
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text smogText;
    [SerializeField] private TMP_Text hintText;

    [Header("Globo de Nima (Feedback)")]
    [SerializeField] private GameObject feedbackBanner;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private Color correctTextColor = new Color(0.08f, 0.45f, 0.15f, 1f);
    [SerializeField] private Color wrongTextColor = new Color(0.75f, 0.1f, 0.1f, 1f);
    [SerializeField] private Color hintTextColor = new Color(0.1f, 0.3f, 0.7f, 1f);

    [Header("Paneles Finales")]
    [SerializeField] private GameObject darkBackground;
    [SerializeField] private GameObject missionCompletePanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Sonidos de este Nivel")]
    [SerializeField] private AudioClip levelSong;       // Cancion unica para este nivel
    [SerializeField] private AudioClip correctClip;     // Acierto en caneca
    [SerializeField] private AudioClip wrongClip;       // Error o caida de basura
    [SerializeField] private AudioClip gameOverClip;    // Sonido de derrota

    [Header("Nivel 3 (Opcional si es Final)")]
    [SerializeField] private bool isFinalLevel = false;
    [SerializeField] private GameObject donSmogObject;
    [SerializeField] private Slider bossHealthSlider;
    [SerializeField] private TMP_Text finalReportText;

    private int classifiedCount = 0;
    private int mistakesCount = 0;
    private float currentTime;
    private float smogPercent = 0f;
    private float feedbackTimer = 0f;
    private float endCooldown = 0f;

    public bool IsGameEnded { get; private set; }
    private bool isVictory = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        Time.timeScale = 1f;
        currentTime = timeLimit;
        classifiedCount = 0;
        mistakesCount = 0;
        IsGameEnded = false;

        if (feedbackBanner != null) feedbackBanner.SetActive(false);
        if (darkBackground != null) darkBackground.SetActive(false);
        if (missionCompletePanel != null) missionCompletePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (bossHealthSlider != null) bossHealthSlider.value = 1f;

        UpdateSmogVisual();
        UpdateHUD();

        // Reproducir la cancion exclusiva de este nivel (o la de respaldo en AudioManager)
        if (AudioManager.Instance != null)
        {
            AudioClip songToPlay = levelSong != null ? levelSong : AudioManager.Instance.levelMusic;
            if (songToPlay != null)
            {
                AudioManager.Instance.PlayMusic(songToPlay);
            }
        }

        // Mensaje inicial de Nima al empezar el nivel
        ShowFeedback($"¡Pulsa [E] junto a la banda para agarrar y soltar! Si necesitas ayuda, presiona [H].", hintTextColor);
        feedbackTimer = 5.0f;
    }

    private void Update()
    {
        if (feedbackTimer > 0f)
        {
            feedbackTimer -= Time.deltaTime;
            if (feedbackTimer <= 0f && feedbackBanner != null)
                feedbackBanner.SetActive(false);
        }

        if (IsGameEnded)
        {
            if (endCooldown > 0f)
            {
                endCooldown -= Time.deltaTime;
            }
            else
            {
                if (isVictory)
                {
                    if (isFinalLevel)
                    {
                        if (Input.GetKeyDown(KeyCode.E)) GoToEndCredits();
                        else if (Input.GetKeyDown(KeyCode.M)) GoToMainMenu();
                    }
                    else
                    {
                        if (Input.GetKeyDown(KeyCode.E)) SceneManager.LoadScene(nextSceneName);
                        else if (Input.GetKeyDown(KeyCode.M)) GoToMainMenu();
                    }
                }
                else
                {
                    if (Input.GetKeyDown(KeyCode.E)) RetryLevel();
                    else if (Input.GetKeyDown(KeyCode.M)) GoToMainMenu();
                }
            }
            return;
        }

        currentTime -= Time.deltaTime;
        if (currentTime <= 0f)
        {
            currentTime = 0f;
            UpdateHUD();
            TriggerGameOver();
            return;
        }

        if (Input.GetKeyDown(KeyCode.H))
            TryUseHint();

        UpdateHUD();
    }

    public void EvaluateDelivery(bool isCorrect, string itemName, WasteCategory expected, string errorHint)
    {
        if (IsGameEnded) return;

        if (isCorrect)
        {
            classifiedCount++;
            smogPercent = Mathf.Clamp(smogPercent - smogHealOnCorrect, 0f, 100f);
            UpdateSmogVisual();
            UpdateBossHealth();
            ShowFeedback($"¡Bien! {itemName} va en {expected.ToString().ToUpper()} (+1)", correctTextColor);

            if (AudioManager.Instance != null && correctClip != null)
                AudioManager.Instance.PlaySfx(correctClip);

            if (classifiedCount >= targetClassified)
                TriggerVictory();
        }
        else
        {
            AddSmog(smogPerMistake, $"¡Error! {errorHint}");
        }

        UpdateHUD();
    }

    public void OnItemMissed(string itemName, WasteCategory expected)
    {
        if (IsGameEnded) return;
        AddSmog(smogPerMistake * 0.8f, $"¡Se cayó {itemName}! Subió el gas metano.");
        UpdateHUD();
    }

    private void AddSmog(float amount, string reason)
    {
        mistakesCount++;
        smogPercent = Mathf.Clamp(smogPercent + amount, 0f, 100f);
        UpdateSmogVisual();
        ShowFeedback(reason, wrongTextColor);

        if (AudioManager.Instance != null && wrongClip != null)
            AudioManager.Instance.PlaySfx(wrongClip);

        if (smogPercent >= 100f)
            TriggerGameOver();
    }

    private void UpdateBossHealth()
    {
        if (bossHealthSlider != null && targetClassified > 0)
            bossHealthSlider.value = 1f - ((float)classifiedCount / targetClassified);

        if (donSmogObject != null && donSmogObject.activeInHierarchy)
            StartCoroutine(FlashBossRed());
    }

    private IEnumerator FlashBossRed()
    {
        SpriteRenderer sr = donSmogObject.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = new Color(1f, 0.4f, 0.4f, 1f);
            yield return new WaitForSeconds(0.18f);
            sr.color = Color.white;
        }
    }

    private void TryUseHint()
    {
        PlayerCarry carry = FindFirstObjectByType<PlayerCarry>();
        if (carry == null || !carry.HasItem)
        {
            ShowFeedback("Recoge primero un residuo de la banda con [E].", hintTextColor);
            return;
        }

        if (hintsLeft <= 0)
        {
            ShowFeedback("Ya no te quedan pistas disponibles.", wrongTextColor);
            return;
        }

        hintsLeft--;
        ShowFeedback($"{carry.CurrentName} va en {carry.CurrentCategory.ToString().ToUpper()}.", hintTextColor);
        UpdateHUD();
    }

    private void ShowFeedback(string msg, Color textColor)
    {
        if (feedbackBanner == null) return;
        feedbackBanner.SetActive(true);
        if (feedbackText != null)
        {
            feedbackText.text = msg;
            feedbackText.color = textColor;
        }
        feedbackTimer = 2.6f;
    }

    private void UpdateSmogVisual()
    {
        if (smogOverlay != null)
        {
            smogOverlay.alpha = (smogPercent / 100f) * 0.9f;
        }
    }

    private void UpdateHUD()
    {
        if (counterText != null)
            counterText.text = $"{classifiedCount} / {targetClassified}";

        if (timeText != null)
        {
            int mins = Mathf.FloorToInt(currentTime / 60f);
            int secs = Mathf.FloorToInt(currentTime % 60f);
            timeText.text = $"{mins:00}:{secs:00}";
        }

        if (smogText != null)
        {
            int s = Mathf.RoundToInt(smogPercent);
            smogText.text = $"{s}%";
            smogText.color = s >= 60 ? wrongTextColor : new Color(0.12f, 0.16f, 0.23f, 1f);
        }

        if (hintText != null)
            hintText.text = $"{hintsLeft}";
    }

    private void TriggerVictory()
    {
        IsGameEnded = true;
        isVictory = true;
        endCooldown = 0.5f;

        if (AudioManager.Instance != null && AudioManager.Instance.missionCompleteClip != null)
            AudioManager.Instance.PlaySfx(AudioManager.Instance.missionCompleteClip);

        int totalAttempts = classifiedCount + mistakesCount;
        int accuracy = totalAttempts > 0 ? Mathf.RoundToInt(((float)classifiedCount / totalAttempts) * 100f) : 100;
        int score = Mathf.Max(0, (classifiedCount * 100) + Mathf.RoundToInt(currentTime * 5f) - (mistakesCount * 25));

        if (isFinalLevel)
        {
            smogPercent = 0f;
            UpdateSmogVisual();
            if (donSmogObject != null) donSmogObject.SetActive(false);
            if (bossHealthSlider != null) bossHealthSlider.gameObject.SetActive(false);

            if (finalReportText != null)
            {
                finalReportText.text = $"¡ARRECIFE SALVADO!\nDon Smog ha sido derrotado.\n\n" +
                    $"Clasificados: {classifiedCount} / {targetClassified}\n" +
                    $"Tasa de Acierto: {accuracy}%\n" +
                    $"Puntaje Final: {score}\n" +
                    $"Insignia: Eco-Ingeniero Maestro";
            }
        }

        if (darkBackground != null) darkBackground.SetActive(true);
        if (missionCompletePanel != null) missionCompletePanel.SetActive(true);
    }

    private void TriggerGameOver()
    {
        IsGameEnded = true;
        isVictory = false;
        endCooldown = 0.5f;

        if (AudioManager.Instance != null && gameOverClip != null)
            AudioManager.Instance.PlaySfx(gameOverClip);

        if (darkBackground != null) darkBackground.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToEndCredits()
    {
        Time.timeScale = 1f;
        MainMenuManager.openCreditsOnLoad = true;
        SceneManager.LoadScene("MainMenu");
    }
}