using TMPro;
using UnityEngine;

public class ScaleGame : MonoBehaviour
{
    public int currentSpeed;
    public float[] speeds;
    public TextMeshProUGUI text;
    public void NextSpeed()
    {
        currentSpeed += 1;
        if (currentSpeed > speeds.Length - 1)
            currentSpeed = 0;

        Time.timeScale = speeds[currentSpeed];
        text.text = "x" + speeds[currentSpeed];
    }
}
