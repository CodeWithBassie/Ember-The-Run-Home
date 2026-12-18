using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioClip musicClip; // drag the MP3 into THIS slot on the script component
    public float volume = 0.3f;

    void Start()
    {
        AudioSource source = GetComponent<AudioSource>();
        if (source != null && musicClip != null)
        {
            source.clip = musicClip;
            source.loop = true;
            source.volume = volume;
            source.Play();
        }
    }
}