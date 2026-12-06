using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float speed;
    public Vector3 posToGo;
    public Vector3 dir;
    [SerializeField] public Dictionary<Vector3, bool> newDic;
    private void FixedUpdate()
    {
        if (Vector3.Distance(transform.position, posToGo) > .01f)
        {
            transform.position = Vector3.Lerp(transform.position, posToGo, speed * Time.fixedDeltaTime);
        }
        else
        {
            transform.position = posToGo;
            var newDir = posToGo + dir;
            if (!newDic.ContainsKey(newDir))
                posToGo = newDir;
            else
            {
                if(dir.x != 0)
                {
                    dir.y = -dir.x;
                    dir.x = 0;
                }
                else if (dir.y != 0)
                {
                    dir.x = dir.y;
                    dir.y = 0;
                }
            }
        }
    }
}
