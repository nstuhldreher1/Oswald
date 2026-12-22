using System.Collections.Generic;
using UnityEngine;

public class SoundEffectLibrary : MonoBehaviour
{
    [SerializeField]
    private SoundEffectGroup[] soundEffectGroups;
    private Dictionary<string, List<AudioClip>> soundEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        soundEffect = new Dictionary<string, List<AudioClip>>();
        foreach (SoundEffectGroup group in soundEffectGroups)
        {
            soundEffect.Add(group.groupName, group.audioClips);
        }
    }

    [System.Serializable]
    public struct SoundEffectGroup
    {
        public string groupName;
        public List<AudioClip> audioClips;
    }
    public AudioClip GetRandomSoundEffect(string groupName)
    {
        if (soundEffect.ContainsKey(groupName))
        {
            List<AudioClip> clips = soundEffect[groupName];
            int randomIndex = Random.Range(0, clips.Count);
            return clips[randomIndex];
        }
        else
        {
            Debug.LogWarning($"Sound effect group '{groupName}' not found.");
            return null;
        }
    }
}
