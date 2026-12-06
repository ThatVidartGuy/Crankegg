using UnityEngine;

public class ObjectScript : MonoBehaviour
{
    public string id;
    private void Start()
    {
        Vector3Int pos = Vector3Int.RoundToInt(transform.position);
        BuildManager.instance.grid.Add(pos, id);
    }
}
