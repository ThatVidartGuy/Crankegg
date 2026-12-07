using UnityEngine;

public class RedireccionarScript : MonoBehaviour
{
    public string id;
    public Vector3Int pos;
    public Vector3 dir;
    private void Start()
    {
        pos = Vector3Int.RoundToInt(transform.position);
        BuildManager.instance.gameobjGrid.Add(pos, id);

        if(dir.x > 0)
        {
            transform.Rotate(0, 0, 0);
        }
        else if(dir.x < 0)
        {
            transform.Rotate(0, 0, 180);
        }
        else if(dir.y > 0)
        {
            transform.Rotate(0, 0, 90);
        }
        else
        {
            transform.Rotate(0, 0, -90);
        }
    }
}
