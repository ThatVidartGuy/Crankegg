using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SetImageColor : MonoBehaviour
{
    private TextMeshProUGUI text;
    private Image image;
    public Colores color = Colores.NEGRO;
    private Outline outline;
    public Colores outlineColor = Colores.BOTONOUTLINE;
    public int lastColor;
    private void Start()
    {
        image = GetComponent<Image>();     
        text = GetComponent<TextMeshProUGUI>();     
        outline = GetComponent<Outline>();
        SetColor();

        lastColor = PaletaColorManager.instance.paletaActual;
    }
    void SetColor()
    {
        if (image)
        {
            Color c = PaletaColorManager.GetColor(color);
            image.color = new Color(c.r, c.g, c.b, image.color.a);
        }
        if (text)
            text.color = PaletaColorManager.GetColor(color);
        if (outline)
            outline.effectColor = PaletaColorManager.GetColor(outlineColor);
    }
    private void Update()
    {
        if (lastColor != PaletaColorManager.instance.paletaActual)
        {
            lastColor = PaletaColorManager.instance.paletaActual;
            SetColor();
        }
    }
}
