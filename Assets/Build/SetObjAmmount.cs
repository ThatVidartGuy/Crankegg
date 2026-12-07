using UnityEngine;

public class SetObjAmmount : MonoBehaviour
{
    public ScriptableObj obj;
    public int ammount;
    private void Start()
    {
        obj.ammount = ammount;
    }
}
