using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1;
    }
public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void Replay()
    {
        SceneManager.LoadScene("Level 1");
    }
}
