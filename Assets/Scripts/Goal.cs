using UnityEngine;
using UnityEngine.UI;

public class Goal : MonoBehaviour
{
    public GameObject winPanel;
    public Text winSummaryText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ShowWinScreen();
        }
    }

    public void ShowWinScreen()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.FinishLevel(false);
        }

        if (winPanel != null)
        {
            winPanel.SetActive(true);
            if (winSummaryText != null && GameManager.Instance != null)
            {
                int coins = ResourceManager.Instance != null ? ResourceManager.Instance.coins : 0;
                winSummaryText.text = $"Уровень пройден!\nВремя: {GameManager.Instance.ElapsedTime:F2} сек.\nСобрано монет: {coins}";
            }
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
