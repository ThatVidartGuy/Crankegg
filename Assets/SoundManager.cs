using UnityEngine;
using UnityEngine.Audio;

public enum SoundType
{
    PASOS,
    MUERTE,
    REBOTE,
    PORTAL,
    UNDO
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundList;
    public static SoundManager instance;
    private AudioSource audioSource;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public static void PlaySound(SoundType sound, float volume = 1)
    {
        var pitch = Random.Range(0.7f, 1.3f);
        instance.audioSource.pitch = pitch;
        instance.audioSource.PlayOneShot(instance.soundList[(int)sound], volume);
    }
}
