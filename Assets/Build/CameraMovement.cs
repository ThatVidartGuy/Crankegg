using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    private Vector3 origen;
    private Vector3 diferencia;
    private Camera cam;
    public bool dragging;
    public float maxX;
    public float maxY;
    private void Awake()
    {
        cam = Camera.main;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            origen = GetMousePos;
        }
        //dragging = Input.GetMouseButton(0);
    }
    private void LateUpdate()
    {
        if (!dragging) return;

        diferencia = GetMousePos - transform.position;
        transform.position = origen - diferencia;

        if(transform.position.x > maxX)
        {
            transform.position = new Vector3(maxX, transform.position.y, transform.position.z);
        }
        if (transform.position.x < -maxX)
        {
            transform.position = new Vector3(-maxX, transform.position.y, transform.position.z);
        }
        if (transform.position.y > maxY)
        {
            transform.position = new Vector3(transform.position.x, maxY, transform.position.z);
        }
        if (transform.position.y < -maxY)
        {
            transform.position = new Vector3(transform.position.x, -maxY, transform.position.z);
        }
    }
    private Vector3 GetMousePos => cam.ScreenToWorldPoint(Input.mousePosition);
}