using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class PlayerMenu : MonoBehaviour
{
    public NavMeshAgent agent;
    public string scene;
    public GameObject goingObj;
    private Animator anim;
    public Animator legAnim;
    public AudioSource walkSound;
    public float wait1;
    public float wait2;
    public TransitionScript transitionScript;
    public RectTransform transition;
    public RectTransform canvasRect;
    private void Start()
    {
        anim = GetComponent<Animator>();

        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        InvokeRepeating("PlaySound", wait1, wait2);
    }
    void PlaySound()
    {
        var pitch = Random.Range(0.7f, 1.3f);
        walkSound.pitch = pitch;
        walkSound.Play();
    }
    void CenterTransition()
    {
        if (transitionScript == null)
        {
            transitionScript = GameObject.FindAnyObjectByType<TransitionScript>();
            transition = transitionScript.otherTransform;
            canvasRect = transitionScript.canvasTranform;
        }

        if (!transition || !canvasRect) return;

        Vector2 ViewportPosition = Camera.main.WorldToViewportPoint(transform.position);
        Vector2 WorldObject_ScreenPosition = new Vector2(
        ((ViewportPosition.x * canvasRect.sizeDelta.x) - (canvasRect.sizeDelta.x * 0.5f)),
        ((ViewportPosition.y * canvasRect.sizeDelta.y) - (canvasRect.sizeDelta.y * 0.5f)));

        transition.anchoredPosition = WorldObject_ScreenPosition;
    }
    private void Update()
    {
        CenterTransition();

        float dist = agent.remainingDistance;
        if (dist != Mathf.Infinity && agent.pathStatus == NavMeshPathStatus.PathComplete && agent.remainingDistance == 0)
        {
            anim.SetInteger("State", 0);
            legAnim.SetInteger("State", 0);
            walkSound.volume = 0;
            return;
        }

        walkSound.volume = 1;

        var x = agent.desiredVelocity.x;
        var y = agent.desiredVelocity.y;

        if(x > 0)
        {
            if(y > x)
            {
                anim.SetInteger("State", 1);
                legAnim.SetInteger("State", 0);
            }
            else if(y < -x)
            {
                anim.SetInteger("State", 0);
                legAnim.SetInteger("State", 0);
            }
            else
            {
                anim.SetInteger("State", 3);
                legAnim.SetInteger("State", 1);
            }
        }
        else if(x < 0)
        {
            if (y > -x)
            {
                anim.SetInteger("State", 1);
                legAnim.SetInteger("State", 0);
            }
            else if (y < x)
            {
                anim.SetInteger("State", 0);
                legAnim.SetInteger("State", 0);
            }
            else
            {
                anim.SetInteger("State", 2);
                legAnim.SetInteger("State", 2);
            }
        }
        else if(x == 0)
        {
            if (y > 0)
            {
                anim.SetInteger("State", 1);
                legAnim.SetInteger("State", 0);
            }
            else if (y < 0)
            {
                anim.SetInteger("State", 0);
                legAnim.SetInteger("State", 0);
            }
        }
    }
}
