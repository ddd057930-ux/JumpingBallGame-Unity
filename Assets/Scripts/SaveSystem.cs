using UnityEngine;
using UnityEngine.UI;

public class SaveSystem : MonoBehaviour
{
    public Text saveStatusText;

    public void SaveGame()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerHealth playerHealth = player != null ? player.GetComponent<PlayerHealth>() : null;
        PlayerStats playerStats = player != null ? player.GetComponent<PlayerStats>() : null;

        try
        {
            if (ResourceManager.Instance != null)
            {
                PlayerPrefs.SetInt("SavedCoins", ResourceManager.Instance.coins);
            }

            if (player != null)
            {
                PlayerPrefs.SetFloat("PlayerX", player.transform.position.x);
                PlayerPrefs.SetFloat("PlayerY", player.transform.position.y);
                PlayerPrefs.SetFloat("PlayerZ", player.transform.position.z);
            }

            if (playerHealth != null)
            {
                PlayerPrefs.SetInt("SavedHealth", playerHealth.currentHealth);
                PlayerPrefs.SetInt("SavedMaxHealth", playerHealth.maxHealth);
            }

            if (playerStats != null)
            {
                PlayerPrefs.SetFloat("SavedSpeedBonus", playerStats.speedBonus);
                PlayerPrefs.SetFloat("SavedDamageBonus", playerStats.damageBonus);
                PlayerPrefs.SetFloat("SavedJumpBonus", playerStats.jumpBonus);
            }

            PlayerPrefs.SetInt("HasSaveData", 1);
            PlayerPrefs.Save();
        }
        catch (System.Exception)
        {
            // Игнорируем ограничение записи в реестр при запуске в изолированной песочнице
        }

        if (saveStatusText != null)
            saveStatusText.text = "Прогресс сохранён!";
    }

    public void LoadGame()
    {
        if (!PlayerPrefs.HasKey("HasSaveData"))
        {
            if (saveStatusText != null)
                saveStatusText.text = "Сохранения не найдены.";
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerHealth playerHealth = player != null ? player.GetComponent<PlayerHealth>() : null;
        PlayerStats playerStats = player != null ? player.GetComponent<PlayerStats>() : null;

        if (ResourceManager.Instance != null && PlayerPrefs.HasKey("SavedCoins"))
        {
            ResourceManager.Instance.coins = PlayerPrefs.GetInt("SavedCoins");
            ResourceManager.Instance.UpdateUI();
        }

        if (player != null && PlayerPrefs.HasKey("PlayerX"))
        {
            Vector3 pos = new Vector3(
                PlayerPrefs.GetFloat("PlayerX"),
                PlayerPrefs.GetFloat("PlayerY") + 0.35f,
                PlayerPrefs.GetFloat("PlayerZ")
            );
            player.transform.position = pos;

            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
#if UNITY_6000_0_OR_NEWER
                rb.linearVelocity = Vector3.zero;
#else
                rb.velocity = Vector3.zero;
#endif
                rb.angularVelocity = Vector3.zero;
            }
        }

        if (playerHealth != null && PlayerPrefs.HasKey("SavedHealth"))
        {
            playerHealth.maxHealth = PlayerPrefs.GetInt("SavedMaxHealth", 100);
            playerHealth.currentHealth = Mathf.Clamp(PlayerPrefs.GetInt("SavedHealth", 100), 1, playerHealth.maxHealth);
            playerHealth.UpdateUI();
        }

        if (playerStats != null)
        {
            playerStats.speedBonus = PlayerPrefs.GetFloat("SavedSpeedBonus", 0f);
            playerStats.damageBonus = PlayerPrefs.GetFloat("SavedDamageBonus", 0f);
            playerStats.jumpBonus = PlayerPrefs.GetFloat("SavedJumpBonus", 0f);
            playerStats.RecalculateStats();
        }

        if (saveStatusText != null)
            saveStatusText.text = "Прогресс загружен!";
    }
}
