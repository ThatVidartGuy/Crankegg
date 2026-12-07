using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerScript : MonoBehaviour
{
    private BuildManager buildManager;
    private Animator anim;
    private Animator legAnim;

    [Header("Positions")]
    public List<Vector3Int> positions;
    public List<Vector3> directions;
    public Vector3 posToGo;
    public Vector3 dir;

    [Header("Movement")]
    public float speed;
    public float cooldown;
    public float waitTime;
    public AnimatedTile movementTile;

    [Header("Wawlk")]
    public bool playingParticle;
    public ParticleSystem particle;
    public AudioSource walkSound;

    [Header("Dead")]
    public AudioSource dieSound;
    public bool dead;

    [Header("Puntaje")]
    public int puntos;
    public TextMeshProUGUI puntosText;
    private void Start()
    {
        anim = GetComponent<Animator>();
        legAnim = transform.GetChild(0).GetComponent<Animator>();

        buildManager = BuildManager.instance;
        posToGo = transform.position;
    }
    private void FixedUpdate()
    {
        if (Vector3.Distance(transform.position, posToGo) > .01f)
        {
            if (!playingParticle)
            {
                particle.Play();
                playingParticle = true;

                if (dir.x > 0)
                {
                    particle.transform.rotation = Quaternion.Euler(0,-90, -90);
                }
                else if (dir.x < 0)
                {
                    particle.transform.rotation = Quaternion.Euler(180, -90, -90);
                }
                else if (dir.y > 0)
                {
                    particle.transform.rotation = Quaternion.Euler(90, -90, -90);
                }
                else
                {
                    particle.transform.rotation = Quaternion.Euler(-90, -90, -90);
                }

                walkSound.pitch = Random.Range(0.7f, 1.3f);
                walkSound.Play();
            }

            transform.position = Vector3.Lerp(transform.position, posToGo, speed * Time.fixedDeltaTime);
        }
        else
        {
            playingParticle = false;
            particle.Stop();
            walkSound.Stop();

            transform.position = posToGo;

            if (dead) return;

            if (cooldown >= waitTime)
            {
                cooldown = 0;
                Vector3Int newDir = Vector3Int.RoundToInt(posToGo + dir);

                if (buildManager.grid.GetTile(newDir)) //Si hay un Tile
                {
                    TileBase tile = buildManager.grid.GetTile(newDir);

                    if (tile.name.Contains("wall"))
                    {
                        Rotate(true);
                    }
                    else if (tile.name.Contains("kill"))
                    {
                        SavePos();

                        CreateSpike(Vector3Int.RoundToInt(transform.position), true);

                        Avanzar(Vector3Int.RoundToInt(newDir));

                        dead = true;
                        dieSound.Play();
                        legAnim.SetInteger("State", 3);
                        anim.SetInteger("State", 4);
                    }
                }
                else if (buildManager.gameobjGrid.ContainsKey(newDir)) //Si hay un GameObj
                {
                    string id = buildManager.gameobjGrid[newDir];

                    if (id.Contains("portal"))
                    {
                        foreach (GameObject portal in GameObject.FindGameObjectsWithTag("Portal"))
                        {
                            var script = portal.GetComponent<PortalScript>();
                            if (script.id == id && script.pos != newDir)
                            {
                                SavePos();

                                CreateSpike(Vector3Int.zero, false);

                                transform.position = portal.transform.position;

                                Avanzar(Vector3Int.RoundToInt(transform.position));
                            }
                        }
                    }

                    if (id.Contains("arrow"))
                    {
                        foreach (GameObject flecha in GameObject.FindGameObjectsWithTag("Arrow"))
                        {
                            var script = flecha.GetComponent<RedireccionarScript>();
                            if (script.pos == newDir)
                            {
                                SavePos();

                                CreateSpike(Vector3Int.RoundToInt(transform.position), true);

                                Avanzar(Vector3Int.RoundToInt(newDir));

                                dir = script.dir;
                                SetAnim();
                            }
                        }
                    }
                    if (id.Contains("trampolin"))
                    {
                        SavePos();

                        CreateSpike(Vector3Int.RoundToInt(transform.position), true);

                        Avanzar(newDir);
                        dir *= 2;
                    }
                }
                else //Nada
                {
                    SavePos();

                    CreateSpike(Vector3Int.RoundToInt(transform.position), true);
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
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Undo();
        }
    }
    void SavePos()
    {
        positions.Add(Vector3Int.RoundToInt(transform.position));
        directions.Add(dir);
    }
    void Undo()
    {
        if (positions.Count < 1) return;

        var lastPos = positions.Count - 1;
        var lastDir = directions.Count - 1;

        if (buildManager.grid.GetTile(positions[lastPos]))
        {
            TileBase tile = buildManager.grid.GetTile(positions[lastPos]);

            if (tile.name.Contains("kill"))
            {
                buildManager.grid.SetTile(positions[lastPos], null);
                puntos--;
                puntosText.text = puntos + " Tiles";
            }
        }

        transform.position = positions[lastPos];
        Avanzar(transform.position);
        dir = directions[lastDir];
        cooldown = -.25f;
        SetAnim();

        dead = false;

        positions.RemoveAt(lastPos);
        directions.RemoveAt(lastDir);
    }
    void Rotate(bool ob)
    {
        var posUp = Vector3Int.RoundToInt(transform.position + Vector3.up);
        var posDown = Vector3Int.RoundToInt(transform.position + Vector3.down);
        var posRight = Vector3Int.RoundToInt(transform.position + Vector3.right);
        var posLeft = Vector3Int.RoundToInt(transform.position + Vector3.left);

        if (dir.x != 0)
        {
            if (CheckIfNotOccupied(posUp))
            {
                dir.x = 0;
                dir.y = 1;
            }
            else if (CheckIfNotOccupied(posDown))
            {
                dir.x = 0;
                dir.y = -1;
            }
            else if (CheckIfNotOccupied(posRight))
            {
                dir.x = 1;
                dir.y = 0;
            }
            else if (CheckIfNotOccupied(posLeft))
            {
                dir.x = -1;
                dir.y = 0;
            }
            else if (ob)
            {
                Rotate90();
            }
        }
        else
        {
            if (CheckIfNotOccupied(posRight))
            {
                dir.x = 1;
                dir.y = 0;
            }
            else if (CheckIfNotOccupied(posLeft))
            {
                dir.x = -1;
                dir.y = 0;
            }
            else if (CheckIfNotOccupied(posUp))
            {
                dir.x = 0;
                dir.y = 1;
            }
            else if (CheckIfNotOccupied(posDown))
            {
                dir.x = 0;
                dir.y = -1;
            }
            else if (ob)
            {
                Rotate90();
            }
        }

        SetAnim();
    }
    void Rotate90()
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
    void SetAnim()
    {
        if (dir.x > 0) 
        { 
            anim.SetInteger("State", 3);
            legAnim.SetInteger("State", 1);
        }
        else if (dir.x < 0)
        { 
            anim.SetInteger("State", 2);
            legAnim.SetInteger("State", 2);
        }
        else if (dir.y > 0)
        {
            anim.SetInteger("State", 1);
            legAnim.SetInteger("State", 0);
        }
        else
        {
            anim.SetInteger("State", 0);
            legAnim.SetInteger("State", 0);
        }
    }
    bool CheckIfNotOccupied(Vector3Int tile)
    {
        return !buildManager.grid.GetTile(tile) && !buildManager.gameobjGrid.ContainsKey(tile);
    }
    void CreateSpike(Vector3Int tile, bool check)
    {
        if (check && !CheckIfNotOccupied(tile)) return;

        Vector3Int pos = Vector3Int.RoundToInt(posToGo);
        buildManager.grid.SetTile(pos, movementTile);

        puntos++;
        puntosText.text = puntos + " Tiles";
    }
    void Avanzar(Vector3 pos)
    {
        posToGo = pos;
        if (dir.x > 1) dir.x /= 2;
        if (dir.y > 1) dir.y /= 2;
    }
}
