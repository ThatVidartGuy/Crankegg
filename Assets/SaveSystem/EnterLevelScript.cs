using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterLevelScript : MonoBehaviour
{
    public string customName;
    public string scene;
    public string id;
    public int maxPuntaje;
    public int estrellas;
    private SaveLoadManager saveLoad;
    private LevelInfoScript levelInfo;
    private SetUILevelInfo setUILevelInfo;
    private Vector3 startSize;
    private Vector3 shouldSize;
    private bool mouseIn;
    public float scaleSpeed;
    private PlayerMenu player;
    public GameObject sprite;
    public string[] levelNeeded;
    public GameObject block;
    public bool unlocked;
    public bool lastLevel;
    private void Start()
    {
        startSize = transform.localScale;
        shouldSize = startSize;

        saveLoad = FindAnyObjectByType<SaveLoadManager>();
        levelInfo = FindAnyObjectByType<LevelInfoScript>();
        setUILevelInfo = FindAnyObjectByType<SetUILevelInfo>();
        player = FindAnyObjectByType<PlayerMenu>();

        StartCoroutine(Load());
    }
    private void Update()
    {
        if (!unlocked)
        {
            return;
        }

        if (player.goingObj == gameObject)
        {
            if (Vector3.Distance(player.transform.position, player.agent.destination) < .5f)
            {
                setUILevelInfo.ShowInfo(estrellas, maxPuntaje, transform.position, scene, customName);
                saveLoad.lastLevel = id;
                sprite.SetActive(false);
            }
            else
            {
                sprite.SetActive(true);
            }
        }
        else sprite.SetActive(true);

        if (mouseIn)
        {
            if (Input.GetMouseButtonDown(0) && player.goingObj != gameObject)
            {
                setUILevelInfo.HideInfo();

                player.agent.SetDestination(transform.position);
                player.goingObj = gameObject;
                player.scene = scene;
            }
        }

        if(Vector3.Distance(transform.localScale, shouldSize) > .05f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, shouldSize, scaleSpeed * Time.fixedDeltaTime);
        }
        else
        {
            transform.localScale = shouldSize;
        }
    }
    IEnumerator Load()
    {
        yield return new WaitUntil(() =>
            saveLoad.loaded);

        if (saveLoad.niveles.ContainsKey(id))
        {
            maxPuntaje = saveLoad.niveles[id].maxPuntos;
            estrellas = saveLoad.niveles[id].estrellas;
        }

        if(saveLoad.lastLevel == id)
        {
            player.agent.enabled = false;
            player.transform.position = transform.position;
            Vector3 camPos= transform.position;
            camPos.z = Camera.main.transform.position.z;
            Camera.main.transform.position = camPos;
            player.goingObj = gameObject;

            setUILevelInfo.ShowInfo(estrellas, maxPuntaje, transform.position, scene, customName);
            saveLoad.lastLevel = id;
            player.agent.enabled = true;
            player.agent.SetDestination(transform.position);
        }

        unlocked = true;

        if (!saveLoad.niveles.ContainsKey(id))
        {
            LevelData newData = new LevelData();
            newData.maxPuntos = 0;
            newData.estrellas = 0;
            newData.puenteAbierto = false;
            saveLoad.niveles.Add(id, newData);
            if(levelNeeded.Length > 0) unlocked = false;
        }

        foreach (string lev in levelNeeded)
        {
            if (saveLoad.niveles.ContainsKey(lev))
            {
                if (saveLoad.niveles[lev].estrellas <= 0) unlocked = false;
            }
            else
            {
                LevelData newData = new LevelData();
                newData.maxPuntos = 0;
                newData.estrellas = 0;
                newData.puenteAbierto = false;
                saveLoad.niveles.Add(lev, newData);
                unlocked = false;
            }
        }

        if (unlocked) block.SetActive(false);
        else if (lastLevel) gameObject.SetActive(false);
    }
    private void OnMouseEnter()
    {
        if (!unlocked) return;

        mouseIn = true;
        levelInfo.ShowInfo(estrellas, maxPuntaje, transform.position);
        shouldSize = shouldSize * 1.05f;
    }   
    private void OnMouseExit()
    {
        if (!unlocked) return;

        mouseIn = false;
        levelInfo.HideInfo();
        shouldSize = startSize;
    }
}
