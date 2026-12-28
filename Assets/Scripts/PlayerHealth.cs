using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;
    public Slider healthSlider;
    public Text healthText;
    public GameObject gameOverPanel;

    [Header("Invincibility (IFrames)")]
    public float invincibilityDuration = 1.5f;
    public bool useCheckpointRespawnOnce = true;

    [HideInInspector]
    public Vector3 respawnPoint;

    private bool isInvincible = false;
    private bool usedFreeCheckpointRespawn = false;
    private Renderer cachedRenderer;

    private void Start()
    {
        currentHealth = maxHealth;
        respawnPoint = transform.position;
        cachedRenderer = GetComponent<Renderer>();
        UpdateUI();
    }

    private void Update()
    {
        // Падение за пределы уровня
        if (transform.position.y < -8f)
        {
            TakeDamage(maxHealth);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isInvincible || currentHealth <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        UpdateUI();

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.TriggerShake(0.25f, 0.25f);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvincibilityFrames());
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UpdateUI();
    }

    private void Die()
    {
        if (useCheckpointRespawnOnce && Checkpoint.HasActiveCheckpoint && !usedFreeCheckpointRespawn)
        {
            usedFreeCheckpointRespawn = true;
            Checkpoint.RespawnPlayer(gameObject);
            StartCoroutine(InvincibilityFrames());
            return;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RespawnAtLastCheckpoint()
    {
        Time.timeScale = 1f;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (Checkpoint.HasActiveCheckpoint)
        {
            Checkpoint.RespawnPlayer(gameObject);
        }
        else
        {
            transform.position = respawnPoint;
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
#if UNITY_6000_0_OR_NEWER
                rb.linearVelocity = Vector3.zero;
#else
                rb.velocity = Vector3.zero;
#endif
                rb.angularVelocity = Vector3.zero;
            }
            currentHealth = maxHealth;
            UpdateUI();
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Checkpoint.ResetCheckpointState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void UpdateUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = 1f;
            healthSlider.value = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
        }

        if (healthText != null)
        {
            healthText.text = $"HP: {currentHealth}/{maxHealth}";
        }
    }

    private IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        float elapsed = 0f;
        while (elapsed < invincibilityDuration)
        {
            if (cachedRenderer != null)
                cachedRenderer.enabled = !cachedRenderer.enabled;
            yield return new WaitForSeconds(0.12f);
            elapsed += 0.12f;
        }

        if (cachedRenderer != null)
            cachedRenderer.enabled = true;
        isInvincible = false;
    }
}
