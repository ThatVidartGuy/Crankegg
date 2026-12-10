using UnityEngine;
using UnityEngine.UI;

public class StarScript : MonoBehaviour
{
    public int id;
    private Image image;
    private PlayerScript playerScript;
    private void Start()
    {
        image = GetComponent<Image>();
        playerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>();
    }
    private void Update()
    {
        if (playerScript.puntos >= playerScript.puntajes[id])
        {
            image.sprite = playerScript.starsSprite[1];
            GetComponent<UiShouldBe>().shouldSize = Vector3.one * 1.1f;
        }
        else
        {
            image.sprite = playerScript.starsSprite[0];
            GetComponent<UiShouldBe>().shouldSize = Vector3.one;
        }
    }
}
