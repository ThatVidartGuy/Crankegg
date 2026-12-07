using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Block", order = 1)]
public class ScriptableObj : ScriptableObject
{
    public int ammount;
    public Tile tile;
    public GameObject prefab;
}
