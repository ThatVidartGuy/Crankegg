using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    private BuildManager buildManager;
    private SpriteRenderer sr;
    private Animator anim;

    [Header("Positions")]
    public Vector3 posToGo;
    public Vector3 dir;
    public Sprite[] sprites;

    [Header("Movement")]
    public float speed;
    public float cooldown;
    public float waitTime;
    public GameObject spikesWalk;

    [Header("Dead")]
    public bool dead;
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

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

            if (dead) return;

            if (cooldown >= waitTime)
            {
                cooldown = 0;
                var newDir = posToGo + dir;

                if (!buildManager.grid.ContainsKey(newDir))
                {
                    CreateSpike();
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
                        CreateSpike();
                        posToGo = newDir;
                        dead = true;
                        anim.SetBool("Dead", true);
                        sr.sprite = sprites[4];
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
    void Rotate()
    {
        if (dir.x != 0)
        {
            dir.y = -dir.x;
            dir.x = 0;

            if(dir.y > 0) sr.sprite = sprites[1];
            else sr.sprite = sprites[0];
        }
        else if (dir.y != 0)
        {
            dir.x = dir.y;
            dir.y = 0;

            if (dir.x > 0) sr.sprite = sprites[2];
            else sr.sprite = sprites[3];
        } 
    }
    void CreateSpike()
    {
        var newSpike = Instantiate(spikesWalk);
        newSpike.transform.position = posToGo;
    }
}
