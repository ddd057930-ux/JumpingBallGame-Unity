using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public string promptText = "Нажмите [E], чтобы активировать механизм";
    public UnityEvent onInteract;
    public Transform linkedGate;
    public Vector3 gateOpenOffset = new Vector3(0f, 3.5f, 0f);

    private bool playerInRange = false;
    private bool isActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Activate();
        }
    }

    public void Activate()
    {
        onInteract?.Invoke();

        if (!isActivated)
        {
            isActivated = true;
            if (linkedGate != null)
            {
                linkedGate.position += gateOpenOffset;
            }

            Renderer rend = GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = new Color(0.2f, 0.85f, 0.35f);
            }
            promptText = "Механизм активирован!";
        }
    }

    private void OnGUI()
    {
        if (playerInRange)
        {
            GUIStyle style = new GUIStyle(GUI.skin.box)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = Color.yellow;
            GUI.Box(new Rect(Screen.width * 0.5f - 190f, Screen.height - 95f, 380f, 40f), promptText, style);
        }
    }
}
