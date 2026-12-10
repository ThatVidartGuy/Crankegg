using TMPro;
using UnityEngine;

public class StepsScript : MonoBehaviour
{
    private TextMeshProUGUI text;
    private PlayerScript playerScript;
    private void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        playerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>();
    }
    private void Update()
    {
        text.text = playerScript.puntos.ToString();
    }
}
