using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    private BuildManager buildManager;


    [Header("Positions")]
    public Vector3 oldPos;
    public Vector3 posToGo;
    public Vector3 dir;

    [Header("Movement")]
    public float speed;
    public float cooldown;
    public float waitTime;
    public float rotation;

    [Header("Dead")]
    public bool dead;
    private void Start()
    {
        buildManager = BuildManager.instance;
        posToGo = transform.position;
    }
    private void FixedUpdate()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, rotation), speed * Time.fixedDeltaTime);

        if (Vector3.Distance(transform.position, posToGo) > .01f)
        {
            transform.position = Vector3.Lerp(transform.position, posToGo, speed * Time.fixedDeltaTime);
        }
        else
        {
            transform.position = posToGo;
            oldPos = transform.position;

            if (dead) return;

            if (cooldown >= waitTime)
            {
                cooldown = 0;
                var newDir = posToGo + dir;

                if (!buildManager.grid.ContainsKey(newDir))
                {
                    posToGo = newDir;
                }
                else
                {
                    string id = buildManager.grid[newDir];

                    if (id == "wall")
                    {
                        Rotate();
                    }
                    else if (id == "spike")
                    {
                        posToGo = newDir;
                        dead = true;
                        print("murio");
                    }
                }
            }
            else
            {
                cooldown += Time.fixedDeltaTime;
            }
        }
    }
    public void Rotate()
    {
        rotation -= 90;
        if (rotation <= -360) rotation = 0;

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
