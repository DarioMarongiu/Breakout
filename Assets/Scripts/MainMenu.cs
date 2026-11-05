using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "Game";

    public void PlayClassic()
    {
        GameSettings.specialMode = false;
        SceneManager.LoadScene(gameSceneName);
    }

    public void PlaySpecial()
    {
        GameSettings.specialMode = true;
        SceneManager.LoadScene(gameSceneName);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
