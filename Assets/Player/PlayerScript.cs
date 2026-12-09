using System.Collections.Generic;
using System.Collections;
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
    public Image pauseImage;
    public Sprite[] pauseSprites;

    [Header("Puntaje")]
    public int puntos;
    public TextMeshProUGUI puntosText;
    public int[] puntajes;
    public Image[] stars;
    public Sprite[] starsSprite;
    public UiShouldBe nextLevel;

    private void Start()
    {
        anim = GetComponent<Animator>();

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

                    if (tile.name.Contains("wall")) Rotate(true);
                    else if (tile.name.Contains("box"))
                    {
                        if ((tileInPos && tileInPos.name.Contains("box")) || onLadder)
                        {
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
                            Rotate(true);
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
        puntosText.text = puntos.ToString();

        if (Input.GetKeyDown(KeyCode.Z))
        {
            StartUndo();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetScene();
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

        var pitch = Random.Range(0.7f, 1.3f);
        SoundManager.PlaySound(SoundType.UNDO);

        var lastPos = positions.Count - 1;
        var lastDir = directions.Count - 1;

        if (buildManager.pasosGrid.GetTile(positions[lastPos]))
        {
            TileBase tile = buildManager.pasosGrid.GetTile(positions[lastPos]);

            if (tile)
            {
                buildManager.pasosGrid.SetTile(positions[lastPos], null);
                ChangePuntos(-1);
            }
        }

        transform.position = positions[lastPos];
        posToGo = transform.position;
        dir = directions[lastDir];

        cooldown = -.5f * Time.timeScale;

        SetAnim();

        dead = false;
        savedDir = false;

        positions.RemoveAt(lastPos);
        directions.RemoveAt(lastDir);
    }
    public void ResetScene()
    {
        Time.timeScale = 1;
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

        if (pauseImage.sprite == pauseSprites[0]) pauseImage.sprite = pauseSprites[1];
        else pauseImage.sprite = pauseSprites[0];
    }
    void ChangePuntos(int change)
    {
        puntos += change;

        bool hasStar = false;

        for (int i = 0; i < puntajes.Length; i++)
        {
            if (puntos >= puntajes[i])
            {
                stars[i].sprite = starsSprite[1];
                stars[i].GetComponent<UiShouldBe>().shouldSize = Vector3.one * 1.1f;
                hasStar = true;
            }
            else
            {
                stars[i].sprite = starsSprite[0];
                stars[i].GetComponent<UiShouldBe>().shouldSize = Vector3.one;
            }
        }

        if (hasStar) nextLevel.GetComponent<UiShouldBe>().shouldPos.y = -70;
        else nextLevel.GetComponent<UiShouldBe>().shouldPos.y = 0;
    }
}