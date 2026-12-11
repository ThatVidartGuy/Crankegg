using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SetUILevelInfo : MonoBehaviour
{
    public SceneAsset scene;
    public GameObject info;
    public Image[] estrellasImages;
    public Sprite[] estrellasSprite;
    public TextMeshProUGUI pasosText;
    public TextMeshProUGUI nameText;
    public bool started;
    public void ShowInfo(int estrellas, int points, Vector3 pos,SceneAsset newScene)
    {
        info.SetActive(true);

        scene = newScene;
        nameText.text = scene.name;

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
    public void Play()
    {
        if (started) return;

        started = true;

        var transition = FindAnyObjectByType<TransitionScript>();
        transition.SceneName = scene.name;
        transition.PlayAnim();
    }
}
