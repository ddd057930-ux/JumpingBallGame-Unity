using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4.5f, -6.5f);
    public float smoothSpeed = 6f;

    private CameraShake shake;

    private void Awake()
    {
        shake = GetComponent<CameraShake>();
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) target = playerObj.transform;
            if (target == null) return;
        }

        Vector3 desiredPos = target.position + offset;
        Vector3 smoothedPos = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);

        Vector3 shakeOffset = shake != null ? shake.CurrentOffset : Vector3.zero;
        transform.position = smoothedPos + shakeOffset;
        transform.LookAt(target.position + Vector3.up * 0.4f);
    }
}
