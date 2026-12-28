using UnityEngine;

public class Rotator : MonoBehaviour
{
    [System.NonSerialized]
    public Vector3 rotationSpeed = new Vector3(0f, 90f, 0f);

    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.World);
    }
}
