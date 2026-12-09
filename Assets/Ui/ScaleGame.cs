using TMPro;
using UnityEngine;

public class ScaleGame : MonoBehaviour
{
    public TextMeshProUGUI text;
    private void Update()
    {
        text.text = Time.timeScale.ToString();
    }
    public void NextSpeed()
    {
        var time = Time.timeScale;

        if(time == 1)
        {
            time = 2;
        }
        else if (time == 2)
        {
            time = 5;
        }
        else
        {
            time = 1;
        }

        Time.timeScale = time;
    }
}
