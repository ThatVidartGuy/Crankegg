using UnityEngine;
using UnityEngine.Tilemaps;

public class SetGridColor : MonoBehaviour
{
    private Tilemap map;
    public Colores color;
    public int lastColor;
    private void Start()
    {
        map = GetComponent<Tilemap>();
        map.color = PaletaColorManager.GetColor(color);
        lastColor = PaletaColorManager.instance.paletaActual;
    }
    private void Update()
    {
        if (lastColor != PaletaColorManager.instance.paletaActual)
        {
            lastColor = PaletaColorManager.instance.paletaActual;
            map.color = PaletaColorManager.GetColor(color);
        }
    }
}
