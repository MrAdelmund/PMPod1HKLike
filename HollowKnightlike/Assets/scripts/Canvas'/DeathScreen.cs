using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreen : MonoBehaviour
{
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        
    }
    public void Restart()
    {
        SceneManager.LoadScene("Level 1");
    }
    
}
