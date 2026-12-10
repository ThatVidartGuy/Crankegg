using UnityEngine;
using UnityEngine.Tilemaps;

public class SetGridColor : MonoBehaviour
{
    private Tilemap map;
    public Colores color;
    private void Start()
    {
        map = GetComponent<Tilemap>();
        map.color = PaletaColorManager.GetColor(color);
    }
}
