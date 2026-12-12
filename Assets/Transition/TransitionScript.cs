using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionScript : MonoBehaviour
{
    public static TransitionScript instance;
    public string SceneName;
    private Animator anim;
    public RectTransform canvasTranform;
    public RectTransform otherTransform;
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
    public void PlayAnim()
    {
        anim.SetTrigger("t");
    }
    public void LoadScene()
    {
        SceneManager.LoadScene(SceneName);
    }
}
