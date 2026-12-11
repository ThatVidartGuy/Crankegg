using TMPro;
using UnityEngine;

public class LevelInfoScript : MonoBehaviour
{
    public GameObject info;
    public SpriteRenderer[] estrellasImages;
    public Sprite[] estrellasSprite;
    public TextMeshProUGUI pasosText;
    public void ShowInfo(int estrellas, int points, Vector3 pos)
    {
        info.SetActive(true);
        transform.position = pos + new Vector3(0, 1.3f, 0);

        estrellasImages[0].sprite = estrellas >= 1 ? estrellasSprite[1] : estrellasSprite[0];
        estrellasImages[1].sprite = estrellas >= 2 ? estrellasSprite[1] : estrellasSprite[0];
        estrellasImages[2].sprite = estrellas >= 3 ? estrellasSprite[1] : estrellasSprite[0];

        pasosText.text = points.ToString();
    }
    public void HideInfo()
    {
        info.SetActive(false);
    }
}
