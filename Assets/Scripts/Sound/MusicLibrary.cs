using System.Collections.Generic;
using UnityEngine;

public class MusicLibrary : MonoBehaviour
{
    [SerializeField]
    private Song[] songs;
    private Dictionary<string, AudioClip> music;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        music = new Dictionary<string, AudioClip>();
        foreach (Song song in songs)
        {
            music.Add(song.name, song.clip);
        }
    }

    [System.Serializable]
    public struct Song
    {
        public string name;
        public AudioClip clip;
    }
    public AudioClip GetMusic(string songName)
    {
        if (music.ContainsKey(songName))
        {
            return music[songName];
        }
        else
        {
            Debug.LogWarning($"Music '{songName}' not found.");
            return null;
        }
    }
}
