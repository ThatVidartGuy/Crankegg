using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Mute : MonoBehaviour
{
    public AudioMixer mixer;
    public string type;
    public Image sprite;
    private int lastColor;
    private void Start()
    {
        lastColor = PaletaColorManager.instance.paletaActual;

        float volume = PlayerPrefs.GetFloat(type);
        mixer.SetFloat(type, volume);

        SetColor();
    }
    private void Update()
    {
        if(lastColor != PaletaColorManager.instance.paletaActual)
        {
            SetColor();
            lastColor = PaletaColorManager.instance.paletaActual;
        }
    }
    void SetColor()
    {
        float volume;
        mixer.GetFloat(type, out volume);
        if (volume == 0)
        {
            sprite.color = PaletaColorManager.GetColor(Colores.CLARO);
        }
        else
        {
            sprite.color = PaletaColorManager.GetColor(Colores.LADRILLOS);
        }
    }
    public void ChangeMute()
    {
        float volume;
        mixer.GetFloat(type, out volume); 
        if(volume != 0)
        {
            mixer.SetFloat(type, 0);
        }
        else 
        { 
            mixer.SetFloat(type, -80);
        }

        mixer.GetFloat(type, out volume);
        PlayerPrefs.SetFloat(type, volume);
        SetColor();
    }
}
