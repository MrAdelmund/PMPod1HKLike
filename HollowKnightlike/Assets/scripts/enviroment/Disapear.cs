using UnityEngine;

public class Disapear : MonoBehaviour
{
    public SpriteRenderer SpriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpriteRenderer.enabled = false;   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
