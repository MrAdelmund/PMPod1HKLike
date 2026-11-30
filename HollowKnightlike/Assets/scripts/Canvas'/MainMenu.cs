using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("Level 1");
    }
    public void Levels()
    {
        SceneManager.LoadScene("Levels");
    }
    public void Settings()
    {
        SceneManager.LoadScene("Settings");
    }
}
