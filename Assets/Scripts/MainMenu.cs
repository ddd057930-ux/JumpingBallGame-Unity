using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "SampleScene";

    public void StartGame()
    {
        Time.timeScale = 1f;
        Checkpoint.ResetCheckpointState();
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenLab2Demo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Lab2_CameraAndUI");
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
