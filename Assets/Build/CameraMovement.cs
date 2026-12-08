using System.Collections;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [Header("Movement")]
    private Vector3 origen;
    private Vector3 diferencia;
    private Camera cam;
    public bool dragging;
    public float maxX;
    public float maxY;

    [Header("Shake")]
    public float strenght;
    public float shakeFade;
    public float shaking;
    public Vector3 startPos;
    private void Awake()
    {
        cam = Camera.main;
        startPos = transform.position;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            origen = GetMousePos;
        }

        if(shaking > 0)
        {
            shaking = Mathf.Lerp(shaking, 0, shakeFade * Time.deltaTime);

            transform.position = RandomOffset();

            if(shaking <= 0.05f)
            {
                shaking = 0;
            }
        }
    }
    private void LateUpdate()
    {
        if (!dragging) return;

        diferencia = GetMousePos - transform.position;
        transform.position = origen - diferencia;

        if (transform.position.x > maxX)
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
    public void ApplyShake()
    {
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