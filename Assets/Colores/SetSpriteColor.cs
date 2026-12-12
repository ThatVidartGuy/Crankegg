using UnityEngine;

public class SetSpriteColor : MonoBehaviour
{
    private SpriteRenderer sr;
    public Colores color;
    public int lastColor;
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = PaletaColorManager.GetColor(color);
        lastColor = PaletaColorManager.instance.paletaActual;
    }
    private void Update()
    {
        if (lastColor != PaletaColorManager.instance.paletaActual)
        {
            lastColor = PaletaColorManager.instance.paletaActual;
            sr.color = PaletaColorManager.GetColor(color);
        }
    }
}
