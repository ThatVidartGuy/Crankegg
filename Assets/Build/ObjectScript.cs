using UnityEngine;

public class ObjectScript : MonoBehaviour
{
    public string id;
    public Vector3Int pos;
    public bool constructed;
    public Vector3 dir;
    private void Start()
    {
        pos = Vector3Int.RoundToInt(transform.position);
        BuildManager.instance.gameobjGrid.Add(pos, gameObject);

        if (dir.x < -5) return;

        if (transform.rotation == Quaternion.Euler(0, 0, 0))
        {
            dir = Vector3.right;
        }
        else if (transform.rotation == Quaternion.Euler(0, 0, 90))
        {
            dir = Vector3.up;
        }
        else if (transform.rotation == Quaternion.Euler(0, 0, 180))
        {
            dir = Vector3.left;
        }
        else
        {
            dir = Vector3.down;
        }
    }
}
