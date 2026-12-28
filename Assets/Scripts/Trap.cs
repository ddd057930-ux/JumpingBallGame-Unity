using System.Collections;
using UnityEngine;

public class Trap : MonoBehaviour
{
    public int damage = 25;
    public float cooldown = 1f;
    public bool blinkingHazard = false;
    public float toggleInterval = 2f;

    private float lastDamageTime = -10f;
    private bool hazardActive = true;
    private Renderer cachedRenderer;
    private Color activeColor = new Color(0.9f, 0.15f, 0.15f);
    private Color safeColor = new Color(0.45f, 0.45f, 0.45f);

    private void Start()
    {
        cachedRenderer = GetComponent<Renderer>();
        if (blinkingHazard)
        {
            StartCoroutine(BlinkRoutine());
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!hazardActive) return;

        if (other.CompareTag("Player") && Time.time >= lastDamageTime + cooldown)
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
                lastDamageTime = Time.time;
            }
        }
    }

    private IEnumerator BlinkRoutine()
    {
        while (true)
        {
            // Предупреждение миганием перед активацией
            if (!hazardActive && cachedRenderer != null)
            {
                cachedRenderer.material.color = new Color(1f, 0.6f, 0.1f);
                yield return new WaitForSeconds(0.45f);
            }

            hazardActive = !hazardActive;
            if (cachedRenderer != null)
            {
                cachedRenderer.material.color = hazardActive ? activeColor : safeColor;
            }

            yield return new WaitForSeconds(toggleInterval);
        }
    }
}
