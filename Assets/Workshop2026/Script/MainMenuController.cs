using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene To Load")]
    public string gameSceneName;

    // Play Button
    public void PlayGame()
    {
        if (!string.IsNullOrEmpty(gameSceneName))
        {
            SceneManager.LoadScene(gameSceneName);
        }
        else
        {
            Debug.LogWarning("Game Scene Name is not assigned!");
        }
    }

    // Exit Button
    public void ExitGame()
    {
        Debug.Log("Game Closed");

        Application.Quit();
    }
}