using System.Collections.Generic;
using UnityEngine;

public enum Colores
{
    NEGRO,
    LADRILLOS,
    CAJAUSADA,
    PERRO,
    CLARO,
    OBJETOS,
    PORTAL1,
    PORTAL2,
    BOTONOUTLINE,
    HARD,
    HARDOUTLINE,
    PISO
}
public class PaletaColorManager : MonoBehaviour
{
    public static PaletaColorManager instance;
    [SerializeField]public List<Paleta> paletas;
    public int paletaActual;
    private void Awake()
    {
        instance = this;
    }
    public static Color GetColor(Colores color)
    {
        Color[] currentPaleta = instance.paletas[instance.paletaActual].colores;
        return (currentPaleta[(int)color]);
    }
}
