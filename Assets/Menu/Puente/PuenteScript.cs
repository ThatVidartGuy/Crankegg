using System.Collections;
using UnityEngine;

public class PuenteScript : MonoBehaviour
{
    public string[] levelOpens;
    private Animator anim;
    private SaveLoadManager saveLoad;
    private void Start()
    {
        anim = GetComponent<Animator>();
        saveLoad = FindAnyObjectByType<SaveLoadManager>();
        StartCoroutine(Load());
    }
    IEnumerator Load()
    {
        yield return new WaitForSecondsRealtime(.1f);

        var open = true;
        foreach (var level in levelOpens) 
        {
            if (saveLoad.niveles.ContainsKey(level))
            {
                var nivel = saveLoad.niveles[level];
                if (nivel.estrellas <= 0)
                {
                    open = false;
                }
            }
        }
        if (open)
        {
            if (saveLoad.niveles[levelOpens[0]].puenteAbierto)
            {
                anim.SetTrigger("Puente");
            }
            else
            {
                anim.SetTrigger("Abrir");
                Invoke(nameof(SetAbierto), .1f);
            }
        }
    }
    private void SetAbierto()
    {
        saveLoad.niveles[levelOpens[0]].puenteAbierto = true;
        saveLoad.SaveGame();
    }
}
