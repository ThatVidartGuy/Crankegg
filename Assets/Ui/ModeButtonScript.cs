using UnityEngine;
using UnityEngine.UI;

public class ModeButtonScript : MonoBehaviour
{
    public Image current;
    public Image left;
    public Image right;
    public bool android;
    private void Update()
    {
        BuildManager build = BuildManager.instance;

        if (android)
        {
            switch (build.modoActual)
            {
                case Modo.Construir:
                    current.sprite = build.modosSprite[0];
                    break;
                case Modo.Borrar:
                    current.sprite = build.modosSprite[1];
                    break;
                case Modo.Mover:
                    current.sprite = build.modosSprite[2];
                    break;
            }
        }
        else
        {
            switch (build.modoActual)
            {
                case Modo.Construir:
                    current.sprite = build.modosSprite[0];
                    left.sprite = build.modosSprite[2];
                    right.sprite = build.modosSprite[1];
                    break;
                case Modo.Borrar:
                    current.sprite = build.modosSprite[1];
                    left.sprite = build.modosSprite[0];
                    right.sprite = build.modosSprite[2];
                    break;
                case Modo.Mover:
                    current.sprite = build.modosSprite[2];
                    left.sprite = build.modosSprite[1];
                    right.sprite = build.modosSprite[0];
                    break;
            }
        }
    }
}
