using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionScript : MonoBehaviour
{
    public static TransitionScript instance;
    public string SceneName;
    private Animator anim;
    public RectTransform canvasTranform;
    public RectTransform otherTransform;
    public AudioSource click;
    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        canvasTranform = GetComponent<RectTransform>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            var pitch = Random.Range(0.7f, 1.3f);
            click.pitch = pitch;
            click.Play();
        }
    }
    public void PlayAnim()
    {
        anim.SetTrigger("t");
    }
    public void LoadScene()
    {
        SceneManager.LoadScene(SceneName);
    }
}
