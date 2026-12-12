using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class CameraMovement : MonoBehaviour
{
    [Header("Movement")]
    public bool menu;
    private Camera cam;
    private Vector3 dragOrigin;
    public float zoomStep;
    public float minCamSize;
    public float maxCamSize;
    public SpriteRenderer mapRenderer;
    private float minX, minY, maxX, maxY;
    public bool android;

    [Header("Shake")]
    public float strenght;
    public float shakeFade;
    public float shaking;
    public Vector3 startPos;
    private void Awake()
    {
        cam = Camera.main;

        minX = mapRenderer.transform.position.x - mapRenderer.bounds.size.x / 2f;
        maxX = mapRenderer.transform.position.x + mapRenderer.bounds.size.x / 2f;

        minY = mapRenderer.transform.position.y - mapRenderer.bounds.size.y / 2f;
        maxY = mapRenderer.transform.position.y + mapRenderer.bounds.size.y / 2f;

#if UNITY_EDITOR
        android = false;
#elif UNITY_ANDROID
        android = true;
#else
        android = false;
#endif
    }
    private void Start()
    {
        cam.backgroundColor = PaletaColorManager.GetColor(Colores.NEGRO);
    }
    private void Update()
    {
        if(shaking > 0)
        {
            shaking = Mathf.Lerp(shaking, 0, shakeFade * Time.deltaTime);

            transform.position = RandomOffset();

            if(shaking <= 0.05f)
            {
                shaking = 0;
            }
        }
        else
        {
            if (!menu)
            {
                if((BuildManager.instance.modoActual == Modo.Mover && android) || !android)
                {
                    PanCamera();
                }
            }
            else PanCamera();
        }
    }
    void PanCamera()
    {
        if ((Input.GetMouseButtonDown(0) && android) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
            dragOrigin = cam.ScreenToWorldPoint(Input.mousePosition);

        if ((Input.GetMouseButton(0) && android) || Input.GetMouseButton(1) || Input.GetMouseButton(2))
        {
            Vector3 difference = dragOrigin - cam.ScreenToWorldPoint(Input.mousePosition);

            cam.transform.position = ClampCam(cam.transform.position + difference);
        }

        var wheel = Input.GetAxis("Mouse ScrollWheel");
        if(wheel < 0) ZoomIn();
        else if (wheel > 0) ZoomOut();
    }
    public void ZoomIn()
    {
        float newSize = cam.orthographicSize + zoomStep;
        cam.orthographicSize = Mathf.Clamp(newSize, minCamSize, maxCamSize);

        cam.transform.position = ClampCam(cam.transform.position);
    }
    public void ZoomOut()
    {
        float newSize = cam.orthographicSize - zoomStep;
        cam.orthographicSize = Mathf.Clamp(newSize, minCamSize, maxCamSize);

        cam.transform.position = ClampCam(cam.transform.position);
    }
    Vector3 ClampCam(Vector3 target)
    {
        float camY = cam.orthographicSize;
        float camX = cam.orthographicSize * cam.aspect;

        float miX = minX + camX;
        float maX = maxX - camX;
        float miY = minY + camY;
        float maY = maxY - camY;

        float newX = Mathf.Clamp(target.x, miX, maX);
        float newY = Mathf.Clamp(target.y, miY, maY);

        return new Vector3(newX, newY, target.z);
    }
    public void ApplyShake()
    {
        startPos = transform.position;
        shaking = strenght;
    }
    Vector3 RandomOffset()
    {
        transform.position = startPos;
        var x = Random.Range(-shaking, shaking);
        var y = Random.Range(-shaking, shaking);
        return transform.position + new Vector3(x, y, 0);
    }
}