using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;
    [SerializeField] public Dictionary<Vector3, string> grid;

    public GameObject wallPrefab;
    public PlayerScript player;
    private void Awake()
    {
        instance = this;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var roundedPos = Vector3Int.RoundToInt(mousePos);
            roundedPos.z = 0;

            if (grid.ContainsKey(roundedPos) || roundedPos == player.oldPos || roundedPos == player.posToGo) 
            {
                print("occupied");
            }
            else
            {
                var newWall = Instantiate(wallPrefab);
                newWall.transform.position = roundedPos;
            }
        }
    }
}
