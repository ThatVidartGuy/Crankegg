using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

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
                Vector3Int newDir = Vector3Int.RoundToInt(posToGo + dir);

                if (buildManager.grid.GetTile(newDir)) //Si hay un Tile
                {
                    TileBase tile = buildManager.grid.GetTile(newDir);

                    if (tile.name == "Wall")
                    {
                        Rotate();
                    }
                    else if (tile.name == "Spike")
                    {
                        CreateSpike(newDir, true);
                        Avanzar(newDir);

                        dead = true;
                        anim.SetBool("Dead", true);
                        sr.sprite = sprites[4];
                        print("murio");
                    }                 
                }
                else if (buildManager.gameobjGrid.ContainsKey(newDir)) //Si hay un GameObj
                {
                    string id = buildManager.gameobjGrid[newDir];
                    
                    if(id.Contains("portal"))
                    {
                        foreach (GameObject portal in GameObject.FindGameObjectsWithTag("Portal"))
                        {
                            var script = portal.GetComponent<PortalScript>();
                            if(script.id == id && script.pos != newDir)
                            {
                                CreateSpike(Vector3Int.zero, false);

                                transform.position = portal.transform.position;

                                Vector3Int newnewDir = Vector3Int.RoundToInt(transform.position + dir);
                                Avanzar(newnewDir);
                            }
                        }
                    }
                }
                else //Nada
                {
                    CreateSpike(newDir, true);
                    Avanzar(newDir);
                } 
            }
            else
            {
                cooldown += Time.fixedDeltaTime;
            }
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Time.timeScale += 1;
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
    bool CheckIfOccupied(Vector3Int tile)
    {
        return !buildManager.grid.GetTile(tile) && !buildManager.gameobjGrid.ContainsKey(tile);
    }
    void CreateSpike(Vector3Int tile, bool check)
    {
        if (check && !CheckIfOccupied(tile)) return;

        Vector3Int pos = Vector3Int.RoundToInt(posToGo);
        buildManager.grid.SetTile(pos, buildManager.spike);
    }
    void Avanzar(Vector3 pos)
    {
        posToGo = pos;
    }
}
