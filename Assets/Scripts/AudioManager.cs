using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private int initialSize = 5;
    [SerializeField] private int maxSize = 10;
    [SerializeField] private AudioSource musicSource;
    private Stack<AudioSource> SFXPool = new Stack<AudioSource>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < initialSize; i++)
        {
            SFXPool.Push(gameObject.AddComponent<AudioSource>());
        }
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (SFXPool.Count > maxSize)
        {
            print("AAA");
            for (int i = 0; i < SFXPool.Count - maxSize; i++) 
            {
                Destroy(SFXPool.Pop());
            }
            return;
        }
        AudioSource newSource = SFXPool.Pop();
        newSource.volume = volume;
        newSource.enabled = true;
        newSource.clip = clip;
        newSource.Play();
        StartCoroutine(WaitAudioForEnd(newSource));
    }

    private IEnumerator WaitAudioForEnd(AudioSource source)
    {
        yield return new WaitWhile(() => source.isPlaying);
        source.loop = false;
        source.enabled = false;
        SFXPool.Push(source);
    }

    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic() => musicSource.Stop(); 
}
