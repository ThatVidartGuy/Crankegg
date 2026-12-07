using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;
    public Tilemap baseGrid;
    public Tilemap constructionGrid;
    [SerializeField]public Dictionary<Vector3Int, GameObject> gameobjBaseGrid;
    [SerializeField] public Dictionary<Vector3Int, GameObject> gameobjConstructionGrid;
    public PlayerScript player;

    [Header("Tiles")]
    public AnimatedTile spike;
    public bool erasing;
    public ScriptableObj building;
    private void Awake()
    {
        instance = this;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            bool onUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

            if (onUI) return;

            var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var roundedPos = Vector3Int.RoundToInt(mousePos);
            roundedPos.z = 0;

            if (erasing) 
            {
                if (constructionGrid.GetTile(roundedPos))
                {
                    constructionGrid.SetTile(roundedPos, null);
                }
                if (gameobjConstructionGrid.ContainsKey(roundedPos))
                {
                    var g = gameobjConstructionGrid[roundedPos];
                    var script = g.GetComponent<ObjectScript>();
                    if(script.scriptableObj.ammount != -1) script.scriptableObj.ammount++;

                    Destroy(g);
                    gameobjConstructionGrid.Remove(roundedPos);
                }
            }
            else if (building != null && !SomethingInPos(roundedPos))
            {
                if(building.tile != null)
                {
                    constructionGrid.SetTile(roundedPos, building.tile);
                }
                else if (building.prefab != null)
                {
                    if (building.ammount != -1 && building.ammount <= 0) return;

                    var newObj = Instantiate(building.prefab);
                    newObj.transform.position = roundedPos;
                    ObjectScript script = newObj.GetComponent<ObjectScript>();
                    script.constructed = true;
                    if (script.scriptableObj.ammount != -1) script.scriptableObj.ammount--;
                }
            }
        }
    }
    bool SomethingInPos(Vector3Int pos)
    {
        return constructionGrid.GetTile(pos)
            || baseGrid.GetTile(pos)
            || gameobjBaseGrid.ContainsKey(pos)
            || gameobjConstructionGrid.ContainsKey(pos)
            || player.posToGo == pos
            || Vector3Int.RoundToInt(player.transform.position) == pos;
    }
}
