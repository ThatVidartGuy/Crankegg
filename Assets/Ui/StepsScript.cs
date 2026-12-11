using TMPro;
using UnityEngine;

public class StepsScript : MonoBehaviour
{
    private TextMeshProUGUI text;
    private LevelManager levelManager;
    private void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        levelManager = FindAnyObjectByType<LevelManager>();
    }
    private void Update()
    {
        text.text = levelManager.puntos.ToString();
    }
}
