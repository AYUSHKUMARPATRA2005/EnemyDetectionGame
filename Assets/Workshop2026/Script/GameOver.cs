using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    [Header("Scenes")]
    public string sceneOne;
    public string sceneTwo;

    // 🔹 Button 1 → Load Scene One
    public void LoadSceneOne()
    {
        if (!string.IsNullOrEmpty(sceneOne))
        {
            SceneManager.LoadScene(sceneOne);
        }
        else
        {
            Debug.LogWarning("Scene One not assigned!");
        }
    }

    // 🔹 Button 2 → Load Scene Two
    public void LoadSceneTwo()
    {
        if (!string.IsNullOrEmpty(sceneTwo))
        {
            SceneManager.LoadScene(sceneTwo);
        }
        else
        {
            Debug.LogWarning("Scene Two not assigned!");
        }
    }

    // 🔹 Button 3 → Exit Game
    public void ExitGame()
    {
        Debug.Log("Game Closed");
        Application.Quit();
    }
}