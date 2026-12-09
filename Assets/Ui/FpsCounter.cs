using TMPro;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    private float fps;
    private TextMeshProUGUI text;
    private void Start()
    {
        Application.targetFrameRate = 60;

        text = GetComponent<TextMeshProUGUI>();

        fps = (int)(1.0f / Time.unscaledDeltaTime);
        text.text = fps + " FPS";

        InvokeRepeating(nameof(GetFPS), 1, 1);
    }
    void GetFPS()
    {
        fps = (int)(1.0f / Time.unscaledDeltaTime);
        text.text = fps + " FPS";
    }
}
