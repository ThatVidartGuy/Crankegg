using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SlotScript : MonoBehaviour
{
    public ScriptableObj obj;
    public bool goma;
    public TextMeshProUGUI ammountText;
    public void Select()
    {
        BuildManager.instance.building = obj;
        BuildManager.instance.erasing = goma;
    }
    private void Update()
    {
        if(obj != null)
        {
            if (obj.ammount != -1) ammountText.text = "x" + obj.ammount;
            else ammountText.text = "";
        }
        else ammountText.text = "";
    }
}
