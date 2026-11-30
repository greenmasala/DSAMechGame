using UnityEngine;

[System.Serializable]
public class Sound 
{
    public SoundType type;
    public AudioClip clip;

    [Range(0f, 1f)]
    public float volume = 1f;

    public float minDistance = 6.7f;
    public float maxDistance = 30f;
}