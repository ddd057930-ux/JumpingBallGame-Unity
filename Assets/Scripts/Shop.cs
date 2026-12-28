using UnityEngine;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
    public GameObject shopPanel;
    public Text statusFeedbackText;

    [Header("Upgrade Costs")]
    public int healthUpgradeCost = 30;
    public int damageUpgradeCost = 25;
    public int speedUpgradeCost = 20;

    private PlayerHealth playerHealth;
    private PlayerStats playerStats;

    private void Start()
    {
        CachePlayerComponents();
        UpdateFeedback("Нажмите [B] для открытия/закрытия магазина улучшений");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B) && shopPanel != null)
        {
            ToggleShop();
        }
    }

    private void CachePlayerComponents()
    {
        if (playerHealth == null) playerHealth = Object.FindAnyObjectByType<PlayerHealth>();
        if (playerStats == null) playerStats = Object.FindAnyObjectByType<PlayerStats>();
    }

    public void ToggleShop()
    {
        if (shopPanel == null) return;
        bool nextState = !shopPanel.activeSelf;
        shopPanel.SetActive(nextState);
        Time.timeScale = nextState ? 0f : 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void BuyHealthUpgrade()
    {
        CachePlayerComponents();
        if (ResourceManager.Instance != null && ResourceManager.Instance.SpendCoins(healthUpgradeCost))
        {
            if (playerHealth != null)
            {
                playerHealth.maxHealth += 20;
                playerHealth.Heal(20);
            }
            healthUpgradeCost += 10;
            UpdateFeedback("Куплено: +20 к макс. здоровью!");
        }
        else
        {
            UpdateFeedback($"Недостаточно монет (нужно {healthUpgradeCost})");
        }
    }

    public void BuyDamageUpgrade()
    {
        CachePlayerComponents();
        if (ResourceManager.Instance != null && ResourceManager.Instance.SpendCoins(damageUpgradeCost))
        {
            if (playerStats != null)
            {
                playerStats.damageBonus += 5f;
                playerStats.jumpBonus += 0.6f;
                playerStats.RecalculateStats();
            }
            damageUpgradeCost += 10;
            UpdateFeedback("Куплено: +5 к силе толчка / +0.6 к прыжку!");
        }
        else
        {
            UpdateFeedback($"Недостаточно монет (нужно {damageUpgradeCost})");
        }
    }

    public void BuySpeedUpgrade()
    {
        CachePlayerComponents();
        if (ResourceManager.Instance != null && ResourceManager.Instance.SpendCoins(speedUpgradeCost))
        {
            if (playerStats != null)
            {
                playerStats.speedBonus += 1.5f;
                playerStats.RecalculateStats();
            }
            speedUpgradeCost += 10;
            UpdateFeedback("Куплено: +1.5 к скорости движения!");
        }
        else
        {
            UpdateFeedback($"Недостаточно монет (нужно {speedUpgradeCost})");
        }
    }

    private void UpdateFeedback(string msg)
    {
        if (statusFeedbackText != null)
        {
            statusFeedbackText.text = msg;
        }
    }
}
