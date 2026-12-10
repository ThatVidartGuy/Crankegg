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
    private void Start()
    {
        image = GetComponent<Image>();
        if (image)   
        { 
            Color c = PaletaColorManager.GetColor(color);
            image.color = new Color(c.r, c.g, c.b, image.color.a);
        }

        text = GetComponent<TextMeshProUGUI>();
        if (text)
            text.color = PaletaColorManager.GetColor(color);

        outline = GetComponent<Outline>();
        if (outline)
            outline.effectColor = PaletaColorManager.GetColor(outlineColor);
    }
}
