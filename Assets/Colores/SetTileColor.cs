using UnityEngine;
using UnityEngine.Tilemaps;

public class SetTileColor : MonoBehaviour
{
    private Tilemap map;
    public Tile[] colorLadrillos;
    public Tile boxUsada;
    private void Start()
    {
        map = GetComponent<Tilemap>();

        foreach (var tile in colorLadrillos)
        {
            tile.color = PaletaColorManager.GetColor(Colores.LADRILLOS);
        }
        boxUsada.color = PaletaColorManager.GetColor(Colores.CAJAUSADA);

        map.RefreshAllTiles();
    }
}
