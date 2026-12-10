using UnityEngine;
using UnityEngine.UI;

public class PauseScript : MonoBehaviour
{
    private Image image;
    private PlayerScript playerScript;
    private void Start()
    {
        image = GetComponent<Image>();
        playerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>();
    }
    private void Update()
    {
        if (playerScript.paused) image.sprite = playerScript.pauseSprites[1];
        else image.sprite = playerScript.pauseSprites[0];
    }
}
