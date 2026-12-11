using UnityEngine;
using UnityEngine.UI;

public class StarScript : MonoBehaviour
{
    public int id;
    private Image image;
    private LevelManager levelManager;
    private void Start()
    {
        image = GetComponent<Image>();
        levelManager = FindAnyObjectByType<LevelManager>();
    }
    private void Update()
    {
        if (levelManager.puntos >= levelManager.puntajes[id])
        {
            image.sprite = levelManager.starsSprite[1];
            GetComponent<UiShouldBe>().shouldSize = Vector3.one * 1.1f;
        }
        else
        {
            image.sprite = levelManager.starsSprite[0];
            GetComponent<UiShouldBe>().shouldSize = Vector3.one;
        }
    }
}
