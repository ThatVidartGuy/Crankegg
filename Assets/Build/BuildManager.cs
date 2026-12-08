using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;
    public Tilemap grid;
    [SerializeField]public Dictionary<Vector3Int, GameObject> gameobjGrid;
    public PlayerScript player;
    public Tile wall;
    private void Awake()
    {
        instance = this;
    }
    private void Update()
    {
        bool onUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        if (onUI) return;

        var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var roundedPos = Vector3Int.RoundToInt(mousePos);
        roundedPos.z = 0;

        if (Input.GetMouseButton(0))
        {   
            if (!SomethingInPos(roundedPos))
            {
                grid.SetTile(roundedPos, wall);
            }
        }
        if (Input.GetMouseButton(1))
        {
            if (SomethingInPos(roundedPos) && grid.GetTile(roundedPos).name.Contains("crate"))
            {
                grid.SetTile(roundedPos, null);
            }
        }
    }
    bool SomethingInPos(Vector3Int pos)
    {
        return grid.GetTile(pos)
            || gameobjGrid.ContainsKey(pos)
            || player.posToGo == pos
            || Vector3Int.RoundToInt(player.transform.position) == pos;
    }
}
