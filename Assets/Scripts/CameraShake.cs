using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }
    public Vector3 CurrentOffset { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void TriggerShake(float duration = 0.25f, float magnitude = 0.22f)
    {
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float damper = 1f - Mathf.Clamp01(elapsed / duration);
            CurrentOffset = Random.insideUnitSphere * (magnitude * damper);
            yield return null;
        }
        CurrentOffset = Vector3.zero;
    }
}
