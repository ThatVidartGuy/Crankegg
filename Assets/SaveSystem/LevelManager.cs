using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public string id;
    SaveLoadManager saveLoad;

    public int puntos;
    public int[] puntajes;

    [Header("UI")]
    public Sprite[] starsSprite;
    public UiShouldBe nextLevel1;
    public UiShouldBe nextLevel2;
    public GameObject canvasPC;
    public GameObject canvasAndroid;

    [Header("Pausa")]
    public bool paused;
    public Sprite[] pauseSprites;
    public bool left;
    private void Awake()
    {
#if UNITY_EDITOR
        canvasPC.SetActive(true);
        canvasAndroid.SetActive(false);
#elif UNITY_ANDROID
        canvasAndroid.SetActive(true);
            canvasPC.SetActive(false);
#else
         canvasPC.SetActive(true);
        canvasAndroid.SetActive(false);
#endif
    }
    private void Start()
    {
        saveLoad = FindAnyObjectByType<SaveLoadManager>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Pausar();
        }
    }
    public void SwitchGameObject(GameObject g)
    {
        g.SetActive(!g.activeSelf);
    }
    public void Save()
    {
        LevelData data = new LevelData();

        if (saveLoad.niveles.ContainsKey(id))
        {
            if (saveLoad.niveles[id].maxPuntos >= puntos)
                data.maxPuntos = saveLoad.niveles[id].maxPuntos;
            else
                data.maxPuntos = puntos;

            int estrellas = 0;
            foreach (int p in puntajes)
            {
                if (puntos >= p)
                {
                    estrellas++;
                }
            }

            if (saveLoad.niveles[id].estrellas >= estrellas)
                estrellas = saveLoad.niveles[id].estrellas;

            data.estrellas = estrellas;
            data.puenteAbierto = saveLoad.niveles[id].puenteAbierto;
            saveLoad.niveles[id] = data;
        }
        else
        {
            data.maxPuntos = puntos;
            data.puenteAbierto = false;

            int estrellas = 0;
            foreach (int p in puntajes)
            {
                if(puntos >= p)
                {
                    estrellas++;
                }
            }

            data.estrellas = estrellas;
            saveLoad.niveles.Add(id, data);
        }
        saveLoad.SaveGame();
    }
    public void SaveAndQuit()
    {
        if (left) return;
        left = true;

        Save();
        Time.timeScale = 1;
        var transition = FindAnyObjectByType<TransitionScript>();
        transition.SceneName = "MainMenu";
        transition.PlayAnim();
    }
    public void Pausar()
    {
        paused = !paused;
    }
}
