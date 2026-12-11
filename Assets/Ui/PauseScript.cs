using UnityEngine;
using UnityEngine.UI;

public class PauseScript : MonoBehaviour
{
    private Image image;
    private LevelManager levelManager;
    private void Start()
    {
        image = GetComponent<Image>();
        levelManager = FindAnyObjectByType<LevelManager>();
    }
    private void Update()
    {
        if (levelManager.paused) image.sprite = levelManager.pauseSprites[1];
        else image.sprite = levelManager.pauseSprites[0];
    }
}
