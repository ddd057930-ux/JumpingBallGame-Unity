using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private static Vector3 lastCheckpointPos;
    private static int lastCheckpointHealth = 100;
    private static int lastCheckpointCoins = 0;
    public static bool HasActiveCheckpoint { get; private set; } = false;

    private bool activatedLocal = false;

    public static void ResetCheckpointState()
    {
        HasActiveCheckpoint = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        lastCheckpointPos = transform.position + Vector3.up * 1.0f;
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null)
        {
            lastCheckpointHealth = Mathf.Max(health.currentHealth, health.maxHealth / 2);
            health.respawnPoint = lastCheckpointPos;
        }

        if (ResourceManager.Instance != null)
        {
            lastCheckpointCoins = ResourceManager.Instance.coins;
        }

        HasActiveCheckpoint = true;

        if (!activatedLocal)
        {
            activatedLocal = true;
            Renderer rend = GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = new Color(0.15f, 0.9f, 0.35f);
            }
            Collectible.SpawnCollectBurst(transform.position + Vector3.up, Color.cyan);
        }
    }

    public static void RespawnPlayer(GameObject player)
    {
        if (player == null) return;

        player.transform.position = lastCheckpointPos;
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

        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.currentHealth = Mathf.Max(lastCheckpointHealth, 50);
            health.UpdateUI();
        }

        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.coins = lastCheckpointCoins;
            ResourceManager.Instance.UpdateUI();
        }
    }
}
