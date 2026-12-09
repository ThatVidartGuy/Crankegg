using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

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
    public Tile box;
    public Tile boxCantTake;
    public Modo modoActual;
    public Sprite[] modosSprite;
    public Image modoImage;
    public Image plusImage;
    public Image minusImage;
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

        if (Input.GetKeyDown(KeyCode.Q))
        {
            CambiarModo(-1);
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            CambiarModo(1);
        }
    }
    bool SomethingInPos(Vector3Int pos)
    {
        return grid.GetTile(pos)
            || pasosGrid.GetTile(pos)
            || gameobjGrid.ContainsKey(pos)
            || player.posToGo == pos
            || Vector3Int.RoundToInt(player.transform.position) == pos;
    }
    public void CambiarModo(int add)
    {
        int modoNumber = (int)modoActual;

        modoNumber += add;
        if (modoNumber < 0) modoNumber = 2;
        if (modoNumber > 2) modoNumber = 0;

        int modoMinus = modoNumber - 1;
        if (modoMinus < 0) modoMinus = 2;

        int modoPlus = modoNumber + 1;
        if (modoPlus > 2) modoPlus = 0;

        modoActual = (Modo)modoNumber;

        modoImage.sprite = modosSprite[modoNumber];
        minusImage.sprite = modosSprite[modoMinus];
        plusImage.sprite = modosSprite[modoPlus];
    }
}
