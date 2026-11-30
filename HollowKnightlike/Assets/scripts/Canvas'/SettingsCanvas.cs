using UnityEngine;

public class SettingsCanvas : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Canvas>().enabled = false;
        Time.timeScale = 1;
    }
    public void Back()
    {
        GetComponent<SettingsCanvas>().enabled = false;
        GetComponent<PauseMenu>().enabled = true;
    }
    
}
