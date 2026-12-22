using UnityEngine;

public class SoundEffectManager: MonoBehaviour
{
    [SerializeField]
    private SoundEffectLibrary soundEffectLibrary;
    [SerializeField]
    private AudioSource audioSource;

    public void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
        if (soundEffectLibrary == null)
        {
            Debug.LogWarning("SoundEffectLibrary is not assigned in the SoundEffectManager.");
        }
    }

    public void PlaySoundEffect(string groupName)
    {
        AudioClip clip = soundEffectLibrary.GetRandomSoundEffect(groupName);
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}