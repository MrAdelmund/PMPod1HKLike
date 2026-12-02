using UnityEngine;
using UnityEngine.UI;




public class AnimatedRawImage : MonoBehaviour
{
    public RawImage rawImage;
    public int columns = 4;
    public int rows = 4;
    public float framesPerSecond = 10f;

    private int totalFrames;
    private float timer;
    private int currentFrame;

    void Start()
    {
        if (rawImage == null) rawImage = GetComponent<RawImage>();
        totalFrames = columns * rows;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f / framesPerSecond)
        {
            timer -= 1f / framesPerSecond;
            currentFrame = (currentFrame + 1) % totalFrames;
            UpdateUV();
        }
    }

    void UpdateUV()
    {
        float width = 1f / columns;
        float height = 1f / rows;

        int col = currentFrame % columns;
        int row = currentFrame / columns;

        // Unity UVs start from the bottom-left, so invert the row to read top-to-bottom
        float x = col * width;
        float y = 1f - ((row + 1) * height);

        rawImage.uvRect = new Rect(x, y, width, height);
    }
}

