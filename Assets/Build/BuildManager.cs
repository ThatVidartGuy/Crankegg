using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

public enum Modo
{
    Construir,
    Borrar,
    Mover
}
public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;
    public Tilemap grid;
    public Tilemap pasosGrid;
    [SerializeField] public Dictionary<Vector3Int, GameObject> gameobjGrid;
    public PlayerScript player;
    public PlayerScript[] players;
    public Tile box;
    public Tile boxCantTake;
    public Modo modoActual;
    public Sprite[] modosSprite;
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
            if (modoActual == Modo.Construir)
            {
                if (!SomethingInPos(roundedPos))
                {
                    grid.SetTile(roundedPos, box);
                }
            }
            else if (modoActual == Modo.Borrar)
            {
                if (grid.GetTile(roundedPos) && grid.GetTile(roundedPos).name == "box")
                {
                    grid.SetTile(roundedPos, null);
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            if (modoActual == Modo.Borrar) modoActual = Modo.Construir;
            else if (modoActual == Modo.Construir) modoActual = Modo.Borrar;
        }
    }
    bool SomethingInPos(Vector3Int pos)
    {
        return grid.GetTile(pos)
            || pasosGrid.GetTile(pos)
            || gameobjGrid.ContainsKey(pos)
            || PlayerInPos(pos)
            || Vector3Int.RoundToInt(player.transform.position) == pos;
    }
    bool PlayerInPos(Vector3Int pos)
    {
        if (players == null || players.Length == 0)
        {
            return player.posToGo == pos;
        }
        else
        {
            foreach (var pl in players)
            {
                if (pl.posToGo == pos) return true;
            }
        }
        return false;
    }
    public void CambiarModo(bool pc)
    {
        if (pc)
        {
            if (modoActual == Modo.Borrar) modoActual = Modo.Construir;
            else if (modoActual == Modo.Construir) modoActual = Modo.Borrar;
        }
        else
        {
            int modoNumber = (int)modoActual;

            modoNumber += 1;
            if (modoNumber > 2) modoNumber = 0;

            modoActual = (Modo)modoNumber;
        }
    }
}
