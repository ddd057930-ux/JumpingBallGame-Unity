using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public SaveSystem saveSystem;
    public bool lockCursorInGameplay = false;

    private bool isPaused = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = lockCursorInGameplay ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !lockCursorInGameplay;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        Checkpoint.ResetCheckpointState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        Checkpoint.ResetCheckpointState();
        SceneManager.LoadScene("MenuScene");
    }

    public void SaveProgress()
    {
        if (saveSystem == null) saveSystem = Object.FindAnyObjectByType<SaveSystem>();
        if (saveSystem != null) saveSystem.SaveGame();
    }

    public void LoadProgress()
    {
        if (saveSystem == null) saveSystem = Object.FindAnyObjectByType<SaveSystem>();
        if (saveSystem != null) saveSystem.LoadGame();
    }
}
