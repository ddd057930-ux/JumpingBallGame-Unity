using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public const string BestTimeKey = "BestTime";

    [System.NonSerialized] public TMP_Text timerText;
    [System.NonSerialized] public Text timerLegacyText;
    [System.NonSerialized] public Text scoreLegacyText;

    private float elapsedTime = 0f;
    private int score = 0;
    private bool isRunning = true;
    private bool isFinished = false;

    public float ElapsedTime => elapsedTime;
    public int Score => score;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (timerText == null && timerLegacyText == null)
        {
            GameObject timerObj = GameObject.Find("TimerText");
            if (timerObj != null)
            {
                timerText = timerObj.GetComponent<TMP_Text>();
                timerLegacyText = timerObj.GetComponent<Text>();
            }
        }
        UpdateTimerUI();
        UpdateScoreUI();
    }

    private void Update()
    {
        if (!isRunning || isFinished) return;

        elapsedTime += Time.deltaTime;
        UpdateTimerUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    public void FinishLevel(bool autoReturnToMenu = false)
    {
        if (isFinished) return;

        isFinished = true;
        isRunning = false;

        float best = PlayerPrefs.GetFloat(BestTimeKey, float.MaxValue);
        if (elapsedTime < best)
        {
            PlayerPrefs.SetFloat(BestTimeKey, elapsedTime);
            PlayerPrefs.Save();
        }

        string msg = $"Финиш! Время: {elapsedTime:F2} сек.";
        if (timerText != null) timerText.text = msg;
        if (timerLegacyText != null) timerLegacyText.text = msg;

        if (autoReturnToMenu)
        {
            Invoke(nameof(ReturnToMenu), 2.0f);
        }
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        Checkpoint.ResetCheckpointState();
        SceneManager.LoadScene("MenuScene");
    }

    private void UpdateTimerUI()
    {
        string formatted = "Время: " + elapsedTime.ToString("F2") + " сек.";
        if (timerText != null) timerText.text = formatted;
        if (timerLegacyText != null) timerLegacyText.text = formatted;
    }

    private void UpdateScoreUI()
    {
        if (scoreLegacyText != null)
        {
            scoreLegacyText.text = "Очки: " + score;
        }
    }
}
