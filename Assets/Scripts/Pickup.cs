using UnityEngine;

public class Pickup : MonoBehaviour
{
    public enum PickupType
    {
        Coin,
        HealthPack
    }

    public PickupType pickupType = PickupType.Coin;
    public int value = 10;
    public AudioClip pickSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (pickupType == PickupType.Coin)
        {
            if (ResourceManager.Instance != null)
                ResourceManager.Instance.AddCoins(value);
            if (GameManager.Instance != null)
                GameManager.Instance.AddScore(value);

            Collectible.SpawnCollectBurst(transform.position, new Color(1f, 0.85f, 0.1f));
        }
        else if (pickupType == PickupType.HealthPack)
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health != null)
                health.Heal(value);

            Collectible.SpawnCollectBurst(transform.position, new Color(0.2f, 0.95f, 0.35f));
        }

        if (pickSound != null)
            AudioSource.PlayClipAtPoint(pickSound, transform.position);

        Destroy(gameObject);
    }
}
