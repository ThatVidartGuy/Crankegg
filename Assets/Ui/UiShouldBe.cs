using UnityEngine;

public class UiShouldBe : MonoBehaviour
{
    public Vector3 shouldPos;
    public Vector3 shouldSize;
    public float speed = 10;
    private void Start()
    {
        shouldPos = transform.localPosition;
        shouldSize = transform.localScale;
    }
    private void Update()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, shouldPos, speed * Time.deltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, shouldSize, speed * Time.deltaTime);
    }
}
