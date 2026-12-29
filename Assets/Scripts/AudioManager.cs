using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using UnityEngine;
using UnityEngine.Rendering;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource[] sfxSources;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySound(AudioClip clip, float volume = 0.1f, bool priority = false, int priorityIndex = 0)
    {
        if (clip == null) { Debug.LogWarning("El AudioClip es NULL"); return; }
        if (sfxSources.Length == 0) { Debug.LogWarning("sfxSources está vacío"); return; }
        if (priority)
        {
            PlayOnPriority(clip, volume, priorityIndex);
            return;
        }
        int availableSourceIndex = 0;
        while (availableSourceIndex < sfxSources.Length && sfxSources[availableSourceIndex].isPlaying)
        {
            availableSourceIndex++;
        }
        if (availableSourceIndex >= sfxSources.Length) { Debug.LogWarning("Todos los sfxSources están ocupados"); return; }
        Debug.Log($"Reproduciendo {clip.name} en source {availableSourceIndex} a volumen {volume}");
        sfxSources[availableSourceIndex].volume = volume;
        sfxSources[availableSourceIndex].clip = clip;
        sfxSources[availableSourceIndex].Play();
    }
    private void PlayOnPriority(AudioClip clip, float volume = 0.1f, int priorityIndex = 0) 
    {
        sfxSources[priorityIndex].volume = volume;
        sfxSources[priorityIndex].clip = clip;
        sfxSources[priorityIndex].Play();
    }

    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic() => musicSource.Stop(); 
}
