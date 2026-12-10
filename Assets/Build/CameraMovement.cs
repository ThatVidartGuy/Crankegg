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
    }
    private void Start()
    {
        cam.backgroundColor = PaletaColorManager.GetColor(Colores.NEGRO);
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            origen = GetMousePos;
        }
        dragging =  Input.GetMouseButton(0);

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
        if (cam.transform.position.z != -10)
            cam.transform.position = new Vector3(cam.transform.position.x,
                cam.transform.position.y, -10);

        if (BuildManager.instance.modoActual != Modo.Mover)
        {
            origen = GetMousePos;
            return;
        }

        if (!dragging || shaking > 0)
        {
            origen = GetMousePos;
            return;
        }

        diferencia = GetMousePos - transform.position;
        transform.position = origen - diferencia;

        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, -maxX, maxX),
            Mathf.Clamp(transform.position.y, -maxY, maxY),
            -10
        );
    }
    private Vector3 GetMousePos => cam.ScreenToWorldPoint(Input.mousePosition);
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