using UnityEngine;

public class move : MonoBehaviour
{
    public float speed;
    public Vector3 posToGo;
    bool mofve;
    public void Set()
    {
        mofve = true;
    }
    private void Update()
    {
        if (!mofve) return;

        if (Vector3.Distance(transform.position, posToGo) > .01f)
        {
            transform.position = Vector3.Lerp(transform.position, posToGo, speed * Time.fixedDeltaTime);
        }
        else
        {
            transform.position = posToGo;
        }
    }
}
