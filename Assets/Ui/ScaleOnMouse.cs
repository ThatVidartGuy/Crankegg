using UnityEngine;
using UnityEngine.EventSystems;

public class ScaleOnMouse : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Vector2 normalSize;
    public Vector2 hoverSize = new Vector2(1.1f, 1.1f);
    private void Start()
    {
        normalSize = transform.localScale;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = hoverSize;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = normalSize;
    }
}
