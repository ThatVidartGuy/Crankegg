using UnityEngine;

public class TrampolinScript : MonoBehaviour
{
    public string id;
    public Vector3Int pos;
    private void Start()
    {
        pos = Vector3Int.RoundToInt(transform.position);
        BuildManager.instance.gameobjGrid.Add(pos, id);
    }
}
