using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    public bool savedDir;

    [Header("Movement")]
    public float speed;
    public float cooldown;
    public float waitTime;
    public AnimatedTile movementTile;
    public int multiplier;

    [Header("Walk")]
    public bool playingParticle;
    public ParticleSystem particle;

    [Header("Dead")]
    public bool dead;

    [Header("Puntaje")]
    public int puntos;
    public TextMeshProUGUI puntosText;

    [Header("Sounds")]
    public AudioSource walkSound;
    public AudioSource dieSound;
    public AudioSource boing;
    public AudioSource portalSound;
    private void Start()
    {
        anim = GetComponent<Animator>();
        legAnim = transform.GetChild(0).GetComponent<Animator>();

        buildManager = BuildManager.instance;
        posToGo = transform.position;
        SavePos();
        SaveDir();
    }
    private void FixedUpdate()
    {
        if (Vector3.Distance(transform.position, posToGo) > .01f)
        {
            if (!playingParticle)
            {
                savedDir = false;

                particle.Play();
                playingParticle = true;

                if (dir.x > 0)
                {
                    particle.transform.rotation = Quaternion.Euler(0, -90, -90);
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

                if (!savedDir)
                {
                    SaveDir();
                    savedDir = true;
                }

                multiplier = 1;

                foreach (GameObject trampolin in GameObject.FindGameObjectsWithTag("Trampolin"))
                {
                    var script = trampolin.GetComponent<ObjectScript>();
                    var pos = Vector3Int.RoundToInt(transform.position);

                    if (script.pos == pos)
                    {
                        multiplier = 2;
                    }
                }

                Vector3Int newDir = Vector3Int.RoundToInt(transform.position + dir * multiplier);

                if (buildManager.baseGrid.GetTile(newDir))//Basegrid
                {
                    TileBase tile = buildManager.baseGrid.GetTile(newDir);

                    if (tile.name.Contains("wall")) Rotate(true);
                    else if (tile.name.Contains("kill")) OnSpike(newDir);
                }
                else if (buildManager.constructionGrid.GetTile(newDir)) //Constructiongrid
                {
                    TileBase tile = buildManager.constructionGrid.GetTile(newDir);

                    if (tile.name.Contains("wall")) Rotate(true);
                }
                else if (buildManager.gameobjBaseGrid.ContainsKey(newDir)) //BaseGameObj
                {
                    GameObject obj = buildManager.gameobjBaseGrid[newDir];
                    ObjectScript script = obj.GetComponent<ObjectScript>();
                    string id = script.id;

                    if (id.Contains("portal"))
                    {
                        OnPortal(newDir, obj, id);
                    }
                    else if (id.Contains("arrow"))
                    {
                        OnArrow(newDir, script);
                    }
                    else
                    {
                        Avanzar(newDir);
                    }
                }
                else if (buildManager.gameobjConstructionGrid.ContainsKey(newDir)) //ConstruccionGameObj
                {
                    GameObject obj = buildManager.gameobjConstructionGrid[newDir];
                    ObjectScript script = obj.GetComponent<ObjectScript>();
                    string id = script.id;

                    if (id.Contains("portal"))
                    {
                        OnPortal(newDir, obj, id);
                    }
                    else if (id.Contains("arrow"))
                    {
                        OnArrow(newDir, script);
                    }
                    else
                    {
                        Avanzar(newDir);
                    }
                }
                else //Nada
                {
                    Avanzar(newDir);
                }
            }
            else
            {
                cooldown += Time.fixedDeltaTime;
            }
        }
    }
    void OnArrow(Vector3Int newDir, ObjectScript script)
    {
        Avanzar(Vector3Int.RoundToInt(newDir));

        dir = script.dir;
        SetAnim();
    }
    void OnPortal(Vector3Int newDir, GameObject obj, string id)
    {
        bool other = false;

        foreach (GameObject portal in GameObject.FindGameObjectsWithTag("Portal"))
        {
            ObjectScript script = portal.GetComponent<ObjectScript>();

            if (script.id == id && script.pos != newDir)
            {
                other = true;

                Avanzar(newDir);

                transform.position = portal.transform.position;
                Avanzar(transform.position);
                SaveDir();
                savedDir = false;

                portalSound.Play();
            }
        }

        if(!other) Avanzar(newDir);
    }
    void OnSpike(Vector3Int newDir)
    {
        Avanzar(newDir);

        dead = true;
        dieSound.Play();
        legAnim.SetInteger("State", 3);
        anim.SetInteger("State", 4);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            StartUndo();
        }
    }
    public void StartUndo()
    {
        StartCoroutine(Undo());
    }
    void SavePos()
    {
        positions.Add(Vector3Int.RoundToInt(transform.position));
    }
    void SaveDir()
    {
        directions.Add(dir);
    }
    IEnumerator Undo()
    {
        yield return new WaitUntil(() =>
            positions.Count == directions.Count);

        if (positions.Count < 2) yield break;

        var lastPos = positions.Count - 1;
        var lastDir = directions.Count - 1;

        if (buildManager.baseGrid.GetTile(positions[lastPos]))
        {
            TileBase tile = buildManager.baseGrid.GetTile(positions[lastPos]);

            if (tile.name.Contains("kill"))
            {
                buildManager.baseGrid.SetTile(positions[lastPos], null);
                puntos--;
                puntosText.text = puntos + " Tiles";
            }
        }

        transform.position = positions[lastPos];
        posToGo = transform.position;
        dir = directions[lastDir];
        cooldown = -.25f;
        SetAnim();

        dead = false;
        savedDir = false;

        positions.RemoveAt(lastPos);
        directions.RemoveAt(lastDir);
    }
    public void ResetScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
    }
    void Rotate(bool ob)
    {
        var posUp = Vector3Int.RoundToInt(transform.position + Vector3.up * multiplier);
        var posDown = Vector3Int.RoundToInt(transform.position + Vector3.down * multiplier);
        var posRight = Vector3Int.RoundToInt(transform.position + Vector3.right * multiplier);
        var posLeft = Vector3Int.RoundToInt(transform.position + Vector3.left * multiplier);

        if (dir.x != 0)
        {
            if (CheckIfNotOccupied(posUp, false))
            {
                dir.x = 0;
                dir.y = 1;
            }
            else if (CheckIfNotOccupied(posDown, false))
            {
                dir.x = 0;
                dir.y = -1;
            }
            else if (CheckIfNotOccupied(posRight, false))
            {
                dir.x = 1;
                dir.y = 0;
            }
            else if (CheckIfNotOccupied(posLeft, false))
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
            if (CheckIfNotOccupied(posRight, false))
            {
                dir.x = 1;
                dir.y = 0;
            }
            else if (CheckIfNotOccupied(posLeft, false))
            {
                dir.x = -1;
                dir.y = 0;
            }
            else if (CheckIfNotOccupied(posUp, false))
            {
                dir.x = 0;
                dir.y = 1;
            }
            else if (CheckIfNotOccupied(posDown, false))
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
    bool CheckIfNotOccupied(Vector3Int tile, bool gameObj)
    {
        if (gameObj)
        {
            return !buildManager.baseGrid.GetTile(tile)
            && !buildManager.constructionGrid.GetTile(tile)
            && !buildManager.gameobjBaseGrid.ContainsKey(tile)
            && !buildManager.gameobjConstructionGrid.ContainsKey(tile);
        }
        else
        {
            return !buildManager.baseGrid.GetTile(tile)
            && !buildManager.constructionGrid.GetTile(tile);
        }
    }
    void CreateSpike(Vector3Int tile, bool check)
    {
        if (check && !CheckIfNotOccupied(tile, true)) return;

        Vector3Int pos = Vector3Int.RoundToInt(posToGo);
        buildManager.baseGrid.SetTile(pos, movementTile);

        puntos++;
        puntosText.text = puntos + " Tiles";
    }
    void Avanzar(Vector3 pos)
    {
        if (multiplier != 1) boing.Play();

        SavePos();
        CreateSpike(Vector3Int.RoundToInt(transform.position), true);
        posToGo = pos;
    }
}
