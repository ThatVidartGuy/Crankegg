using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float speed;
    public Vector3 oldPos;
    public Vector3 posToGo;
    public Vector3 dir;
    public BuildManager buildManager;
    public float cooldown;
    public float waitTime;
    private void Start()
    {
        buildManager = BuildManager.instance;
        posToGo = transform.position;
    }
    private void FixedUpdate()
    {
        if (Vector3.Distance(transform.position, posToGo) > .01f)
        {
            transform.position = Vector3.Lerp(transform.position, posToGo, speed * Time.fixedDeltaTime);
        }
        else
        {
            transform.position = posToGo;
            oldPos = transform.position;

            if(cooldown >= waitTime)
            {          
                var newDir = posToGo + dir;
                if (!buildManager.grid.ContainsKey(newDir))
                { 
                    posToGo = newDir;
                    cooldown = 0;
                }
                else
                {
                    if (dir.x != 0)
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
            else
            {
                cooldown += Time.fixedDeltaTime;
            }   
        }
    }
}
