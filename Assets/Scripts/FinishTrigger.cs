using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    public GameManager gameManager;
    [System.NonSerialized]
    public Goal goalUI;

    private void Start()
    {
        if (gameManager == null)
            gameManager = Object.FindAnyObjectByType<GameManager>();
        if (goalUI == null)
            goalUI = GetComponent<Goal>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (goalUI != null && goalUI.winPanel != null)
        {
            goalUI.ShowWinScreen();
        }
        else if (gameManager != null)
        {
            gameManager.FinishLevel(true);
        }
    }
}
