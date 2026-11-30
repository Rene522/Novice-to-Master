
using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private Sound[] sounds; //creates array of sounds

    public static AudioManager instance; //audiomanager object reference

    private void Awake()
    {
        if (instance == null) //checks for audiomanagers
        {
            instance = this; //if none, this is the audiomanager
        }
        else //if duplicate
        {
            Destroy(gameObject); //destroy duplicate
            return;
        }

        DontDestroyOnLoad(gameObject); //dont destroy when moving scenes

        foreach (Sound s in sounds) //sets up each sound in inspector
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
            s.source.playOnAwake = s.playOnAwake;
        }
    }

    public void PlaySFX(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name); //searches for sound

        if (s == null) //if no sound output error message
        {
            Debug.LogWarning("Sound: " + name + " not found");
            return;
        }

        s.source.PlayOneShot(s.clip); //play sound
    }

    public void StopSFX(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name); //searches for sound

        if (s == null) //if no sound output error message
        {
            Debug.LogWarning("Sound: " + name + " not found");
            return;
        }

        s.source.Stop(); //stop sound (stops all instances of that audio)
    }
}
