using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private MusicLibrary musicLibrary;


    public void PlayMusic(string songName)
    {
        AudioClip musicClip = musicLibrary.GetMusic(songName);
        if (musicClip != null)
        {
            PlayMusicClip(musicClip);
        }
    }

    private void PlayMusicClip(AudioClip clip)
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
}