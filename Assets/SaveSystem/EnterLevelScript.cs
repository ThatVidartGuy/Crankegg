using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterLevelScript : MonoBehaviour
{
    public SceneAsset scene;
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
        if(player.goingObj == gameObject)
        {
            if (Vector3.Distance(player.transform.position, player.agent.destination) < .5f)
            {
                setUILevelInfo.ShowInfo(estrellas, maxPuntaje, transform.position,scene);
            }
        }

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
    }
    private void OnMouseEnter()
    {
        mouseIn = true;
        levelInfo.ShowInfo(estrellas, maxPuntaje, transform.position);
        shouldSize = shouldSize * 1.05f;
    }   
    private void OnMouseExit()
    {
        mouseIn = false;
        levelInfo.HideInfo();
        shouldSize = startSize;
    }
}
