using UnityEngine;

public class WallScript : MonoBehaviour
{
    private void Start()
    {
        Vector3Int pos = Vector3Int.RoundToInt(transform.position);
        BuildManager.instance.grid.Add(pos, "wall");
    }
}
