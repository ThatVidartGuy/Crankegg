using TMPro;
using UnityEngine;

public class ScaleGame : MonoBehaviour
{
    public TextMeshProUGUI text;
    public bool tenX;
    private void Update()
    {
        text.text = Time.timeScale.ToString();
    }
    public void NextSpeed()
    {
        var time = Time.timeScale;

        if (!tenX)
        {
            if (time == 1)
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
        }
        else
        {
            if (time == 1)
            {
                time = 2;
            }
            else if (time == 2)
            {
                time = 5;
            }
            else if (time == 5)
            {
                time = 10;
            }
            else if (time == 10)
            {
                time = 50;
            }
            else
            {
                time = 1;
            }
        }
        

        Time.timeScale = time;
    }
}
