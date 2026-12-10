using UnityEngine;

public class SetSpriteColor : MonoBehaviour
{
    private SpriteRenderer sr;
    public Colores color;
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = PaletaColorManager.GetColor(color);
    }
}
