using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int value = 10;
    public AudioClip pickSound;
    public Color burstColor = new Color(1f, 0.85f, 0.15f);

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (ResourceManager.Instance != null)
            ResourceManager.Instance.AddCoins(value);

        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(value);

        if (pickSound != null)
            AudioSource.PlayClipAtPoint(pickSound, transform.position);

        SpawnCollectBurst(transform.position, burstColor);
        Destroy(gameObject);
    }

    public static void SpawnCollectBurst(Vector3 pos, Color color)
    {
        GameObject fx = new GameObject("CollectBurstFX");
        fx.transform.position = pos;
        ParticleSystem ps = fx.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 0.45f;
        main.startSpeed = 3.5f;
        main.startSize = 0.18f;
        main.startColor = color;
        main.loop = false;
        main.duration = 0.5f;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 14) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.2f;

        ps.Play();
        Object.Destroy(fx, 1.0f);
    }
}
