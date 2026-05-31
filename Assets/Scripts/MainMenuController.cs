using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Numele Scenelor")]
    public string selectSceneName = "SelectScene";
    public string instructionsSceneName = "InstructionsScene";

    public void PlayGame()
    {
        SceneManager.LoadScene(selectSceneName);
    }

    public void OpenInstructions()
    {
        SceneManager.LoadScene(instructionsSceneName);
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }
}