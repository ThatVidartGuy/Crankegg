using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class EggdogTutorial : MonoBehaviour
{
    public Vector3[] positions;
    public float speed;
    public int timesMoved;
    public Animator feet;
    public bool moving;
    public GameObject paso;
    bool placed;
    public void Move()
    {
        moving = true;
    }
    private void FixedUpdate()
    {
        if (!moving)
        {
            feet.SetInteger("State", 3);
            return;
        }

        Vector3 posToGo = positions[timesMoved];

        if (Vector3.Distance(transform.position, posToGo) > .01f)
        {
            if (!placed)
            {
                var newPaso = Instantiate(paso);
                newPaso.transform.position = transform.position;
                placed = true;
            }
            transform.position = Vector3.Lerp(transform.position, posToGo, speed * Time.fixedDeltaTime);
        }
        else
        {
            if(timesMoved < positions.Length - 1)
            {
                timesMoved++;
                posToGo = positions[timesMoved];

                placed = false;

                if (posToGo.x == 0)
                {
                    GetComponent<Animator>().SetInteger("State", 0);
                }
                else
                {
                    GetComponent<Animator>().SetInteger("State", 3);
                }

                feet.SetInteger("State", 0);
            }
            else
            {
                feet.SetInteger("State", 3);
            }
        }
    }
}
