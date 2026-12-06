using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;
    public Tilemap grid;
    [SerializeField]public Dictionary<Vector3Int, string> gameobjGrid;
    public PlayerScript player;

    [Header("Tiles")]
    public Tile wall;
    public AnimatedTile spike;
    private void Awake()
    {
        instance = this;
    }
    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var roundedPos = Vector3Int.RoundToInt(mousePos);
            roundedPos.z = 0;

            if(grid.GetTile(roundedPos) || gameobjGrid.ContainsKey(roundedPos) || roundedPos == player.posToGo)
            {
                print("occupied");
            }
            else
            {
                grid.SetTile(roundedPos, wall);
            }
        }
    }
}
