using UnityEngine;
using UnityEngine.EventSystems;

public class ScaleOnMouse : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Vector2 normalSize;
    public Vector2 hoverSize = new Vector2(1.1f, 1.1f);
    private Vector2 shouldSize;
    private void Start()
    {
        normalSize = transform.localScale;
        shouldSize = normalSize;
    }
    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, shouldSize, 10f * Time.deltaTime);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        shouldSize = hoverSize;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        shouldSize = normalSize;
    }
}
