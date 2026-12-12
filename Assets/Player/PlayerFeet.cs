using UnityEngine;

public class PlayerFeet : MonoBehaviour
{
    public AudioSource walkSound;
    private void Start()
    {
        walkSound = GetComponent<AudioSource>();
    }
    void PlaySound()
    {
        var pitch = Random.Range(0.8f, 1.2f);
        walkSound.Play();
    }
}
