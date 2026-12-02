using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelsScene : MonoBehaviour
{
    public void Back()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void LoadLevelOne()
    {
        SceneManager.LoadScene("Level 1");
    }
    public void LoadLevelTwo()
    {
        SceneManager.LoadScene("Level 2");
    }
    public void LoadLevelThree()
    {
        SceneManager.LoadScene("Level 3");
    }
    public void LoadLevelFour()
    {
        SceneManager.LoadScene("Level 4");
    }
    public void LoadBossOne()
    {
        SceneManager.LoadScene("level 5 (boss)");
    }
}
