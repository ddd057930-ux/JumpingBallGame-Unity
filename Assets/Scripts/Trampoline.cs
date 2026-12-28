using UnityEngine;

public class Trampoline : MonoBehaviour
{
    public float bounceForce = 11.5f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
#if UNITY_6000_0_OR_NEWER
                Vector3 v = rb.linearVelocity;
                v.y = 0f;
                rb.linearVelocity = v;
#else
                Vector3 v = rb.velocity;
                v.y = 0f;
                rb.velocity = v;
#endif
                rb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);
            }

            if (CameraShake.Instance != null)
            {
                CameraShake.Instance.TriggerShake(0.18f, 0.12f);
            }
        }
    }
}
