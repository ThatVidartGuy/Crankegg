using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
    private BuildManager buildManager;
    private Animator anim;
    public Animator spriteAnim;
    public Animator legAnim;
    public bool dead;

    [Header("Positions")]
    public List<Vector3Int> positions;
    public List<Vector3> directions;
    [SerializeField] public Dictionary<Vector3Int, List<Vector3Int>> paredes;
    public Vector3 posToGo;
    public Vector3 dir;
    public bool savedDir;

    [Header("Movement")]
    public float speed;
    public float cooldown;
    public float waitTime;
    public int multiplier;
    public RuleTile pasoUp;
    public RuleTile pasoDown;
    public RuleTile pasoRight;
    public RuleTile pasoLeft;

    [Header("Walk")]
    public bool playingParticle;
    public ParticleSystem particle;
    public bool onLadder;
    private bool jumped;

    [Header("Pausa")]
    public bool paused;
    public Sprite[] pauseSprites;

    [Header("Puntaje")]
    public int puntos;
    public int[] puntajes;
    public Sprite[] starsSprite;
    public UiShouldBe nextLevel1;
    public UiShouldBe nextLevel2;
    public GameObject canvasPC;
    public GameObject canvasAndroid;
    private void Awake()
    {
#if UNITY_PLATFORM_ANDROID
            canvasAndroid.SetActive(true);
            canvasPC.SetActive(false);
#else
        canvasPC.SetActive(true);
        canvasAndroid.SetActive(false);
#endif
    }
    private void Start()
    {
        anim = GetComponent<Animator>();

        buildManager = BuildManager.instance;
        posToGo = transform.position;

        canvasAndroid.SetActive(true);
    }

    private void FixedUpdate()
    {
        if (Vector3.Distance(transform.position, posToGo) > .01f)
        {
            if (!playingParticle)
            {
                var posInt = Vector3Int.RoundToInt(transform.position);
                var tileInPos = buildManager.grid.GetTile(posInt);
                if (tileInPos && tileInPos.name == "box")
                {
                    if (!paredes.ContainsKey(posInt)) paredes.Add(posInt, new List<Vector3Int>());
                    paredes[posInt].Add(posInt);
                    buildManager.grid.SetTile(posInt, buildManager.boxCantTake);
                }

                savedDir = false;
                playingParticle = true;

                if (jumped) return;
                particle.Play();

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

                SoundManager.PlaySound(SoundType.PASOS);

                spriteAnim.SetTrigger("Walk");
            }

            transform.position = Vector3.Lerp(transform.position, posToGo, speed * Time.fixedDeltaTime);
        }
        else
        {
            playingParticle = false;
            particle.Stop();

            transform.position = posToGo;

            if (dead || paused) return;

            if (cooldown >= waitTime)
            {
                cooldown = 0;

                if (!savedDir)
                {
                    SaveDir();
                    savedDir = true;
                }

                jumped = false;
                multiplier = 1;

                var pos = Vector3Int.RoundToInt(transform.position);
                var tileInPos = buildManager.grid.GetTile(pos);

                foreach (GameObject trampolin in GameObject.FindGameObjectsWithTag("Trampolin"))
                {
                    var script = trampolin.GetComponent<ObjectScript>();

                    if (script.pos == pos)
                    {
                        multiplier = 2;
                    }
                }

                onLadder = false;
                foreach (GameObject escalera in GameObject.FindGameObjectsWithTag("Escalera"))
                {
                    var script = escalera.GetComponent<ObjectScript>();

                    if (script.pos == pos)
                    {
                        onLadder = true;
                    }
                }
                Vector3Int newDir = Vector3Int.RoundToInt(transform.position + dir * multiplier);

                if (buildManager.grid.GetTile(newDir))//Grid
                {
                    TileBase tile = buildManager.grid.GetTile(newDir);

                    if (tile.name.Contains("wall")) Rotate();
                    else if (tile.name.Contains("box"))
                    {
                        if ((tileInPos && tileInPos.name.Contains("box")) || onLadder)
                        {
                            if (onLadder)
                            {
                                var posInt = Vector3Int.RoundToInt(newDir);
                                var tileInPos2 = buildManager.grid.GetTile(posInt);
                                if (tileInPos2 && tileInPos2.name == "box")
                                {
                                    if (!paredes.ContainsKey(posInt)) paredes.Add(posInt, new List<Vector3Int>());
                                    paredes[posInt].Add(posInt);
                                    buildManager.grid.SetTile(posInt, buildManager.boxCantTake);
                                }
                            }

                            if (buildManager.pasosGrid.GetTile(newDir))
                            {
                                OnSpike(newDir);
                            }
                            else
                            {
                                Avanzar(newDir);
                            }
                        }
                        else
                        {
                            Rotate();
                        }
                    }
                    else if (tile.name.Contains("kill")) OnSpike(newDir);
                }
                else if (buildManager.gameobjGrid.ContainsKey(newDir)) //Gameobj
                {
                    GameObject obj = buildManager.gameobjGrid[newDir];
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
                else if (buildManager.pasosGrid.GetTile(newDir))//Paso
                {
                    TileBase tile = buildManager.pasosGrid.GetTile(newDir);

                    if (tile)
                        OnSpike(newDir);
                }
                else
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
    void Box()
    {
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

                SoundManager.PlaySound(SoundType.PORTAL);
            }
        }

        if (!other) Avanzar(newDir);
    }
    void OnSpike(Vector3Int newDir)
    {
        Avanzar(newDir);
        Camera.main.GetComponent<CameraMovement>().ApplyShake();

        dead = true;
        SoundManager.PlaySound(SoundType.MUERTE);
        legAnim.SetInteger("State", 3);
        anim.SetInteger("State", 4);
    }
    private void Update()
    {
        if (dead)
        {
            legAnim.SetInteger("State", 3);
            anim.SetInteger("State", 4);

            if (directions.Count > positions.Count)
            {
                positions.Add(positions.Last());
            }
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            StartUndo();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetScene();
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Pausar();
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

        var nextPos = Vector3Int.RoundToInt(transform.position + dir);
    }
    IEnumerator Undo()
    {
        yield return new WaitUntil(() =>
            positions.Count == directions.Count);

        if (positions.Count < 1) yield break;

        var pitch = Random.Range(0.7f, 1.3f);
        SoundManager.PlaySound(SoundType.UNDO);

        var index = positions.Count - 1;

        if (buildManager.pasosGrid.GetTile(positions[index]))
        {
            TileBase tile = buildManager.pasosGrid.GetTile(positions[index]);

            if (tile && tile.name.Contains("kill"))
            {
                buildManager.pasosGrid.SetTile(positions[index], null);
                ChangePuntos(-1);
            }
        }

        if (paredes.ContainsKey(positions[index]))
        {
            var grid = buildManager.grid;
            foreach (var wallPos in paredes[positions[index]])
            {
                var tile = grid.GetTile(wallPos);
                if (tile && tile.name == buildManager.boxCantTake.name)
                {
                    bool anotherBox = false;

                    foreach (var posRotated in paredes.Values)
                    {
                        if (posRotated == paredes[positions[index]])
                            continue;

                        foreach (Vector3Int posWall in posRotated)
                        {
                            if (posWall == wallPos)
                            {
                                if (grid.GetTile(posWall) && grid.GetTile(posWall).name == buildManager.boxCantTake.name)
                                {
                                    anotherBox = true;
                                }
                            }
                        }
                    }

                    if (!anotherBox) grid.SetTile(wallPos, buildManager.box);
                }
            }

            paredes.Remove(positions[index]);
        }

        transform.position = positions[index];
        posToGo = transform.position;
        dir = directions[index];

        cooldown = -.5f * Time.timeScale;

        SetAnim();

        dead = false;
        savedDir = false;

        positions.RemoveAt(index);
        directions.RemoveAt(index);
    }
    public void ResetScene()
    {
        Time.timeScale = 1;
        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
    }
    void Rotate()
    {
        if (!FirstRotate())
        {
            Die();
        }

        SetAnim();
    }
    bool FirstRotate()
    {
        var originalDir = dir;

        var pos = Vector3Int.RoundToInt(transform.position);

        if (!paredes.ContainsKey(pos)) paredes.Add(pos, new List<Vector3Int>());

        Vector3[] dirOrden = new Vector3[] {
            Vector3.down,
            Vector3.left,
            Vector3.up,
            Vector3.right};

        if (dir.x > 0)
        {
            dirOrden = new Vector3[] {
            Vector3.right,
            Vector3.up,
            Vector3.down,
            Vector3.left};
        }
        else if (dir.x < 0)
        {
            dirOrden = new Vector3[] {
            Vector3.left,
            Vector3.up,
            Vector3.down,
            Vector3.right};
        }
        else if (dir.y > 0)
        {
            dirOrden = new Vector3[] {
            Vector3.up,
            Vector3.left,
            Vector3.right,
            Vector3.down};
        }
        else if (dir.y < 0)
        {
            dirOrden = new Vector3[] {
            Vector3.down,
            Vector3.left,
            Vector3.right,
            Vector3.up};
        }

        dir = dirOrden[0];
        if (CheckRotation(pos)) return true;

        dir = dirOrden[1];
        if (CheckRotation(pos)) return true;

        dir = dirOrden[2];
        if (CheckRotation(pos)) return true;

        dir = dirOrden[3];
        if (CheckRotation(pos)) return true;

        dir = originalDir;
        return false;
    }
    bool CheckRotation(Vector3Int pos)
    {
        var posNext = Vector3Int.RoundToInt(transform.position + dir * multiplier);

        paredes[pos].Add(posNext);
        var tile = buildManager.grid.GetTile(posNext);
        if (tile && tile.name == "box")
        {
            buildManager.grid.SetTile(posNext, buildManager.boxCantTake);
        }

        if (CheckIfNotOccupied(posNext)) return true;

        return false;
    }
    void Die()
    {
        Camera.main.GetComponent<CameraMovement>().ApplyShake();

        positions.Add(Vector3Int.RoundToInt(transform.position));
        dead = true;
        SoundManager.PlaySound(SoundType.MUERTE);
        legAnim.SetInteger("State", 3);
        anim.SetInteger("State", 4);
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
        if (buildManager.pasosGrid.GetTile(tile))
        {
            return false;
        }
        else if (buildManager.grid.GetTile(tile))
        {
            var gridTile = buildManager.grid.GetTile(tile);
            if (!gridTile.name.Contains("box")) return false;

            var pos = Vector3Int.RoundToInt(transform.position);
            var tileInPos = buildManager.grid.GetTile(pos);
            if (tileInPos && tileInPos.name.Contains("box") || onLadder)
            {
                return true;
            }
            else return false;
        }
        else
        {
            return true;
        }
    }
    void CreateSpike(Vector3Int tile)
    {
        var gridTile = buildManager.grid.GetTile(tile);
        var occupied = gridTile || buildManager.gameobjGrid.ContainsKey(tile);
        if (occupied)
        {
            bool onbox = gridTile && gridTile.name.Contains("box");
            if (!onbox)
            {
                return;
            }
        }

        RuleTile selectedTile = pasoUp;

        if (dir.x > 0)
        {
            selectedTile = pasoRight;
        }
        else if (dir.x < 0)
        {
            selectedTile = pasoLeft;
        }
        else if (dir.y > 0)
        {
            selectedTile = pasoUp;
        }
        else
        {
            selectedTile = pasoDown;
        }

        Vector3Int pos = Vector3Int.RoundToInt(posToGo);
        buildManager.pasosGrid.SetTile(pos, selectedTile);

        ChangePuntos(1);
    }
    void Avanzar(Vector3 pos)
    {
        if (multiplier != 1)
        {
            jumped = true;

            SoundManager.PlaySound(SoundType.REBOTE);
            spriteAnim.SetTrigger("Voltereta");

            if (dir.x > 0)
            {
                spriteAnim.SetInteger("Dir", 0);
            }
            else if (dir.x < 0)
            {
                spriteAnim.SetInteger("Dir", 1);
            }
            else if (dir.y > 0)
            {
                spriteAnim.SetInteger("Dir", 2);
            }
            else
            {
                spriteAnim.SetInteger("Dir", 3);
            }
        }
        SavePos();
        CreateSpike(Vector3Int.RoundToInt(transform.position));
        posToGo = pos;
        onLadder = false;
    }
    public void Pausar()
    {
        paused = !paused;
    }
    void ChangePuntos(int change)
    {
        puntos += change;

        bool hasStar = false;

        for (int i = 0; i < puntajes.Length; i++)
        {
            if (puntos >= puntajes[i])
            {
                hasStar = true;
            }
        }

        if (hasStar)
        { 
            nextLevel1.GetComponent<UiShouldBe>().shouldPos.y = -70;
            nextLevel2.GetComponent<UiShouldBe>().shouldPos.y = -70;
        }
        else
        {
            nextLevel1.GetComponent<UiShouldBe>().shouldPos.y = 0;
            nextLevel2.GetComponent<UiShouldBe>().shouldPos.y = 0;
        }
    }
}