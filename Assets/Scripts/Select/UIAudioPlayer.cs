using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UIAudioPlayer : MonoBehaviour
{
    public static UIAudioPlayer Instance;

    // AUDIO CLIPS
    [Serializable]
    public struct NamedClip
    {
        public string name;
        public AudioClip clip;
    }

    public List<NamedClip> allUIClips = new();

    public static event Action<string> OnUIEvent;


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

    public static void UIEvent(string clipName) => OnUIEvent?.Invoke(clipName);

    private void OnEnable()
    {
        if (Instance != this) return;

        OnUIEvent += PlayClip;
    }

    private void OnDisable()
    {
        OnUIEvent -= PlayClip;
    }

    private void PlayClip(string clipName) => AudioManager.Instance.PlaySound(FindNamedClip(clipName));

    private AudioClip FindNamedClip(string clipName)
    {
        for (int i = 0; i < allUIClips.Count; i++)
        {
            if (allUIClips[i].name == clipName) return allUIClips[i].clip;
        }
        return null;
    }
}
